using ModelClasses;
using ModelTrainer.Configuration;
using ModelTrainer.Dataset;
using ModelTrainer.Training;

namespace ModelTrainer.Benchmarks;

public static class BenchmarkRunner
{
    public static void PrintFeatureBaseline(IReadOnlyList<TrainingExample> examples, int midiMin)
    {
        var frequencyError = 0.0;
        var semitoneError = 0.0;
        var exact = 0;
        var count = 0;
        var printed = 0;
        foreach (var example in examples)
        {
            for (var time = 0; time < example.TimeSteps; time++)
            {
                var expected = Enumerable.Range(0, example.NoteCount)
                    .Where(note => example.OnsetLabels[time, note] > 0.5 && (time == 0 || example.OnsetLabels[time - 1, note] <= 0.5))
                    .OrderBy(note => note)
                    .ToArray();
                if (expected.Length == 0)
                    continue;

                var end = Math.Min(example.TimeSteps, time + 12);
                var predicted = Enumerable.Range(0, example.NoteCount)
                    .Select(note => new { Note = note, Score = Enumerable.Range(time, end - time).Average(t => example.Features[t, note]) })
                    .OrderByDescending(candidate => candidate.Score)
                    .Take(expected.Length)
                    .Select(candidate => candidate.Note)
                    .OrderBy(note => note)
                    .ToArray();

                for (var i = 0; i < expected.Length; i++)
                {
                    var expectedMidi = midiMin + expected[i];
                    var predictedMidi = midiMin + predicted[i];
                    var difference = Math.Abs(predictedMidi - expectedMidi);
                    semitoneError += difference;
                    frequencyError += Math.Abs(MidiToFrequency(predictedMidi) - MidiToFrequency(expectedMidi));
                    if (difference == 0) exact++;
                    count++;
                    if (printed < 12)
                    {
                        Console.WriteLine($"  CQT sample {example.Name}: expected {NoteName(expectedMidi)} ({expectedMidi}), strongest {NoteName(predictedMidi)} ({predictedMidi}), error={difference} st");
                        printed++;
                    }
                }
            }
        }
        Console.WriteLine($"Untrained CQT argmax baseline: {frequencyError / Math.Max(1, count):0.00} Hz / {semitoneError / Math.Max(1, count):0.00} semitones, exact={exact / (double)Math.Max(1, count):P1}, n={count}");
        Console.WriteLine();
    }

    public static void PrintTemplateBaseline(LstmOnsetsFramesModel model, IReadOnlyList<TrainingExample> examples)
    {
        var frequencyError = 0.0;
        var semitoneError = 0.0;
        var exact = 0;
        var count = 0;
        foreach (var example in examples)
        {
            var scores = model.CalculateTemplateScores(example.Features);
            for (var time = 0; time < example.TimeSteps; time++)
            {
                var expected = Enumerable.Range(0, example.NoteCount)
                    .Where(note => example.OnsetLabels[time, note] > 0.5 && (time == 0 || example.OnsetLabels[time - 1, note] <= 0.5))
                    .OrderBy(note => note)
                    .ToArray();
                if (expected.Length == 0)
                    continue;
                var end = Math.Min(example.TimeSteps, time + 12);
                var predicted = Enumerable.Range(0, example.NoteCount)
                    .Select(note => new { Note = note, Score = Enumerable.Range(time, end - time).Average(t => scores[t, note]) })
                    .OrderByDescending(candidate => candidate.Score)
                    .Take(expected.Length)
                    .Select(candidate => candidate.Note)
                    .OrderBy(note => note)
                    .ToArray();
                for (var i = 0; i < expected.Length; i++)
                {
                    var expectedMidi = model.Options.MidiMin + expected[i];
                    var predictedMidi = model.Options.MidiMin + predicted[i];
                    var difference = Math.Abs(predictedMidi - expectedMidi);
                    semitoneError += difference;
                    frequencyError += Math.Abs(MidiToFrequency(predictedMidi) - MidiToFrequency(expectedMidi));
                    if (difference == 0) exact++;
                    count++;
                }
            }
        }
        Console.WriteLine($"Learned-template argmax baseline: {frequencyError / Math.Max(1, count):0.00} Hz / {semitoneError / Math.Max(1, count):0.00} semitones, exact={exact / (double)Math.Max(1, count):P1}, n={count}");
        Console.WriteLine();
    }

    public static void RunSmokeBenchmarks(DatasetSplit split, TrainingOptions options)
    {
        Console.WriteLine("Smoke benchmark: tiny overfit check");
        var tiny = split.Training.Take(Math.Min(12, split.Training.Count)).ToArray();
        if (tiny.Length == 0)
        {
            Console.WriteLine("  skipped: no training examples");
            return;
        }

        var model = LstmOnsetsFramesModel.Create(options.Model, options.Seed + 99);
        var before = Metrics.Evaluate(model, tiny, options.Training.FramePositiveWeight, options.Training.OnsetPositiveWeight);
        var trainerOptions = new TrainerOptions
        {
            Epochs = 5,
            LearningRate = options.Training.LearningRate,
            FramePositiveWeight = options.Training.FramePositiveWeight,
            OnsetPositiveWeight = options.Training.OnsetPositiveWeight,
            GradientClip = options.Training.GradientClip,
            WeightDecay = options.Training.WeightDecay,
            NegativeSequencesPerPositive = options.Training.NegativeSequencesPerPositive,
            EarlyStoppingPatience = 0,
            ProgressEveryExamples = 0
        };
        var trainer = new OnsetsFramesTrainer(model, trainerOptions);
        trainer.Train(new DatasetSplit(tiny, tiny));
        var after = Metrics.Evaluate(model, tiny, options.Training.FramePositiveWeight, options.Training.OnsetPositiveWeight);
        Console.WriteLine($"  frame loss: {before.FrameLoss:0.0000} -> {after.FrameLoss:0.0000}");
        Console.WriteLine($"  frame F1:   {before.FrameF1:0.000} -> {after.FrameF1:0.000}");
        Console.WriteLine();
    }

    public static void PrintFinalReport(TrainingReport report)
    {
        Console.WriteLine();
        Console.WriteLine("Final benchmark report");
        Print("Training", report.Training);
        Print("Validation", report.Validation);
        Print("Test", report.Test);
        Console.WriteLine($"Best epoch: {report.BestEpoch}");
        Console.WriteLine($"Elapsed: {report.Elapsed}");
        Console.WriteLine();
    }

    public static void PrintTestByCategory(
        LstmOnsetsFramesModel model,
        DatasetSplit split,
        TrainingOptions options,
        MetricSet validation)
    {
        Console.WriteLine("Held-out test pitch error by category");
        foreach (var category in split.Test.GroupBy(example => example.Category).OrderBy(group => group.Key))
        {
            var metrics = Metrics.Evaluate(
                model,
                category.ToArray(),
                options.Training.FramePositiveWeight,
                options.Training.OnsetPositiveWeight,
                validation.FrameThreshold,
                validation.OnsetThreshold);
            Console.WriteLine(
                $"{category.Key,-11}: {metrics.OnsetPitchFrequencyMaeHz,8:0.00} Hz, " +
                $"{metrics.OnsetPitchSemitoneMae,5:0.00} semitones, exact={metrics.ExactPitchAccuracy:P1}, " +
                $"within 1 st={metrics.WithinOneSemitoneAccuracy:P1}, n={metrics.PitchComparisons}");
        }
        Console.WriteLine();
    }

    private static void Print(string name, MetricSet metrics)
    {
        Console.WriteLine($"{name}: frame loss={metrics.FrameLoss:0.0000}, onset loss={metrics.OnsetLoss:0.0000}, frame P/R/F1={metrics.FramePrecision:0.000}/{metrics.FrameRecall:0.000}/{metrics.FrameF1:0.000} @ {metrics.FrameThreshold:0.00}, onset P/R/F1={metrics.OnsetPrecision:0.000}/{metrics.OnsetRecall:0.000}/{metrics.OnsetF1:0.000} @ {metrics.OnsetThreshold:0.00}");
        Console.WriteLine($"{name}: onset pitch MAE={metrics.OnsetPitchFrequencyMaeHz:0.00} Hz / {metrics.OnsetPitchSemitoneMae:0.00} semitones, exact={metrics.ExactPitchAccuracy:P1}, within 1 semitone={metrics.WithinOneSemitoneAccuracy:P1}, comparisons={metrics.PitchComparisons}");
    }

    private static double MidiToFrequency(int midi)
        => 440.0 * Math.Pow(2.0, (midi - 69) / 12.0);

    private static string NoteName(int midi)
    {
        string[] names = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };
        return $"{names[(midi % 12 + 12) % 12]}{midi / 12 - 1}";
    }
}



