using ModelClasses;
using ModelTrainer.Dataset;

namespace ModelTrainer.Training;

public static class Metrics
{
    public static MetricSet Evaluate(
        LstmOnsetsFramesModel model,
        IReadOnlyList<TrainingExample> examples,
        double framePositiveWeight,
        double onsetPositiveWeight,
        double? frameThreshold = null,
        double? onsetThreshold = null)
    {
        var frameLoss = 0.0;
        var onsetLoss = 0.0;
        var frameWeightSum = 0.0;
        var onsetWeightSum = 0.0;
        var frameScores = frameThreshold.HasValue ? null : new List<ScoreLabel>();
        var onsetScores = onsetThreshold.HasValue ? null : new List<ScoreLabel>();
        var frameConfusion = new Confusion();
        var onsetConfusion = new Confusion();
        var frequencyError = 0.0;
        var semitoneError = 0.0;
        var exactPitches = 0;
        var withinOneSemitone = 0;
        var pitchComparisons = 0;

        foreach (var example in examples)
        {
            var prediction = model.Predict(example.Features);
            Accumulate(
                example.FrameLabels,
                prediction.FrameProbabilities,
                framePositiveWeight,
                frameThreshold,
                ref frameLoss,
                ref frameWeightSum,
                frameScores,
                frameConfusion);
            Accumulate(
                example.OnsetLabels,
                prediction.OnsetProbabilities,
                onsetPositiveWeight,
                onsetThreshold,
                ref onsetLoss,
                ref onsetWeightSum,
                onsetScores,
                onsetConfusion);
            AccumulatePitchErrors(
                model.Options.MidiMin,
                example.OnsetLabels,
                prediction.FrameProbabilities,
                prediction.OnsetProbabilities,
                ref frequencyError,
                ref semitoneError,
                ref exactPitches,
                ref withinOneSemitone,
                ref pitchComparisons);
        }

        var frameResult = frameThreshold.HasValue
            ? frameConfusion.Result(frameThreshold.Value)
            : FindBestThreshold(frameScores!);
        var onsetResult = onsetThreshold.HasValue
            ? onsetConfusion.Result(onsetThreshold.Value)
            : FindBestThreshold(onsetScores!);

        return new MetricSet
        {
            FrameLoss = frameLoss / Math.Max(1e-9, frameWeightSum),
            OnsetLoss = onsetLoss / Math.Max(1e-9, onsetWeightSum),
            FramePrecision = frameResult.Precision,
            FrameRecall = frameResult.Recall,
            FrameF1 = frameResult.F1,
            FrameThreshold = frameResult.Threshold,
            OnsetPrecision = onsetResult.Precision,
            OnsetRecall = onsetResult.Recall,
            OnsetF1 = onsetResult.F1,
            OnsetThreshold = onsetResult.Threshold,
            OnsetPitchFrequencyMaeHz = frequencyError / Math.Max(1, pitchComparisons),
            OnsetPitchSemitoneMae = semitoneError / Math.Max(1, pitchComparisons),
            ExactPitchAccuracy = exactPitches / (double)Math.Max(1, pitchComparisons),
            WithinOneSemitoneAccuracy = withinOneSemitone / (double)Math.Max(1, pitchComparisons),
            PitchComparisons = pitchComparisons
        };
    }

    private static void Accumulate(
        double[,] labels,
        double[,] probabilities,
        double positiveWeight,
        double? threshold,
        ref double loss,
        ref double weightSum,
        List<ScoreLabel>? scores,
        Confusion confusion)
    {
        for (var time = 0; time < labels.GetLength(0); time++)
        {
            for (var note = 0; note < labels.GetLength(1); note++)
            {
                var target = labels[time, note];
                var probability = Math.Clamp(probabilities[time, note], 1e-6, 1.0 - 1e-6);
                var weight = target > 0.5 ? positiveWeight : 1.0;
                loss += weight * (-(target * Math.Log(probability) + (1.0 - target) * Math.Log(1.0 - probability)));
                weightSum += weight;
                if (threshold.HasValue)
                    confusion.Add(probability >= threshold.Value, target > 0.5);
                else
                    scores!.Add(new ScoreLabel(probability, target > 0.5));
            }
        }
    }

    private static void AccumulatePitchErrors(
        int midiMin,
        double[,] onsetLabels,
        double[,] frameProbabilities,
        double[,] onsetProbabilities,
        ref double frequencyError,
        ref double semitoneError,
        ref int exactPitches,
        ref int withinOneSemitone,
        ref int comparisons)
    {
        var timeSteps = onsetLabels.GetLength(0);
        var noteCount = onsetLabels.GetLength(1);
        for (var time = 0; time < timeSteps; time++)
        {
            var expected = new List<int>();
            for (var note = 0; note < noteCount; note++)
            {
                if (onsetLabels[time, note] > 0.5 && (time == 0 || onsetLabels[time - 1, note] <= 0.5))
                    expected.Add(note);
            }
            if (expected.Count == 0)
                continue;

            var searchEnd = Math.Min(timeSteps, time + 12);
            var predicted = Enumerable.Range(0, noteCount)
                .Select(note => new
                {
                    Note = note,
                    Score = Enumerable.Range(time, searchEnd - time).Average(t => frameProbabilities[t, note])
                        + 0.25 * Enumerable.Range(time, searchEnd - time).Max(t => onsetProbabilities[t, note])
                })
                .OrderByDescending(candidate => candidate.Score)
                .Take(expected.Count)
                .Select(candidate => candidate.Note)
                .OrderBy(note => note)
                .ToArray();
            expected.Sort();

            for (var index = 0; index < expected.Count; index++)
            {
                var expectedMidi = midiMin + expected[index];
                var predictedMidi = midiMin + predicted[index];
                var semitones = Math.Abs(predictedMidi - expectedMidi);
                semitoneError += semitones;
                frequencyError += Math.Abs(MidiToFrequency(predictedMidi) - MidiToFrequency(expectedMidi));
                if (semitones == 0)
                    exactPitches++;
                if (semitones <= 1)
                    withinOneSemitone++;
                comparisons++;
            }
        }
    }

    private static ThresholdResult FindBestThreshold(IReadOnlyList<ScoreLabel> scores)
    {
        var best = new ThresholdResult(0.5, 0.0, 0.0, 0.0);
        for (var index = 1; index < 96; index++)
        {
            var threshold = index / 100.0;
            var confusion = new Confusion();
            foreach (var score in scores)
                confusion.Add(score.Probability >= threshold, score.Target);
            var result = confusion.Result(threshold);
            if (result.F1 > best.F1)
                best = result;
        }
        return best;
    }

    private static double MidiToFrequency(int midi)
        => 440.0 * Math.Pow(2.0, (midi - 69) / 12.0);

    private readonly record struct ScoreLabel(double Probability, bool Target);
    private readonly record struct ThresholdResult(double Threshold, double Precision, double Recall, double F1);

    private sealed class Confusion
    {
        private long _truePositive;
        private long _falsePositive;
        private long _falseNegative;

        public void Add(bool predicted, bool target)
        {
            if (predicted && target) _truePositive++;
            else if (predicted) _falsePositive++;
            else if (target) _falseNegative++;
        }

        public ThresholdResult Result(double threshold)
        {
            var precision = _truePositive + _falsePositive == 0 ? 0.0 : _truePositive / (double)(_truePositive + _falsePositive);
            var recall = _truePositive + _falseNegative == 0 ? 0.0 : _truePositive / (double)(_truePositive + _falseNegative);
            var f1 = precision + recall == 0.0 ? 0.0 : 2.0 * precision * recall / (precision + recall);
            return new ThresholdResult(threshold, precision, recall, f1);
        }
    }
}
