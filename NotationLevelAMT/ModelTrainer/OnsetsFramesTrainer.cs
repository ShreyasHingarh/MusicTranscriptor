using System.Diagnostics;
using ModelClasses;
using ModelTrainer.Configuration;
using ModelTrainer.Dataset;

namespace ModelTrainer.Training;

public sealed class OnsetsFramesTrainer
{
    private readonly LstmOnsetsFramesModel _model;
    private readonly TrainerOptions _options;
    private readonly AdamState _optimizer = new();
    private readonly Random _samplingRandom = new(20260718);

    public OnsetsFramesTrainer(LstmOnsetsFramesModel model, TrainerOptions options)
    {
        _model = model;
        _options = options;
    }

    public TrainingReport Train(DatasetSplit split)
    {
        var stopwatch = Stopwatch.StartNew();
        var shuffleRandom = new Random(20260706);
        var training = split.Training
            .SelectMany(example => Enumerable.Repeat(
                example,
                string.Equals(example.Category, "chords", StringComparison.OrdinalIgnoreCase)
                    ? Math.Max(1, _options.ChordExampleMultiplier)
                    : 1))
            .ToArray();
        LearnSpectralTemplates(split.Training);
        var bestModel = LstmOnsetsFramesModel.Create(_model.Options, seed: 0);
        bestModel.CopyParametersFrom(_model);
        var initialValidation = Metrics.Evaluate(_model, split.Validation, _options.FramePositiveWeight, _options.OnsetPositiveWeight);
        var bestScore = Score(initialValidation);
        var bestEpoch = 0;
        var epochsWithoutImprovement = 0;
        Console.WriteLine($"Initial validation: frame F1={initialValidation.FrameF1:0.000}, onset F1={initialValidation.OnsetF1:0.000}, pitch MAE={initialValidation.OnsetPitchSemitoneMae:0.00} st");

        for (var epoch = 1; epoch <= _options.Epochs; epoch++)
        {
            Shuffle(training, shuffleRandom);
            var seen = 0;
            foreach (var example in training)
            {
                var gradients = ComputeGradients(example);
                _model.Apply(gradients, _optimizer, _options.LearningRate, _options.GradientClip, _options.WeightDecay);
                seen++;
                if (_options.ProgressEveryExamples > 0 && seen % _options.ProgressEveryExamples == 0)
                    Console.Write(".");
            }

            var trainingSample = training.Take(Math.Min(training.Length, 48)).ToArray();
            var trainMetrics = Metrics.Evaluate(_model, trainingSample, _options.FramePositiveWeight, _options.OnsetPositiveWeight);
            var validationMetrics = Metrics.Evaluate(_model, split.Validation, _options.FramePositiveWeight, _options.OnsetPositiveWeight);
            var score = Score(validationMetrics);
            Console.WriteLine();
            Console.WriteLine(
                $"Epoch {epoch,2}/{_options.Epochs}: train frame loss={trainMetrics.FrameLoss:0.0000}, " +
                $"val frame loss={validationMetrics.FrameLoss:0.0000}, val frame F1={validationMetrics.FrameF1:0.000}, " +
                $"val onset F1={validationMetrics.OnsetF1:0.000}, pitch MAE={validationMetrics.OnsetPitchSemitoneMae:0.00} st");

            if (score > bestScore + 0.0005)
            {
                bestScore = score;
                bestEpoch = epoch;
                epochsWithoutImprovement = 0;
                bestModel.CopyParametersFrom(_model);
            }
            else
            {
                epochsWithoutImprovement++;
                if (_options.EarlyStoppingPatience > 0 && epochsWithoutImprovement >= _options.EarlyStoppingPatience)
                {
                    Console.WriteLine($"Early stopping after {epoch} epochs; restoring epoch {bestEpoch}.");
                    break;
                }
            }
        }

        _model.CopyParametersFrom(bestModel);
        stopwatch.Stop();

        var validation = Metrics.Evaluate(_model, split.Validation, _options.FramePositiveWeight, _options.OnsetPositiveWeight);
        var test = Metrics.Evaluate(
            _model,
            split.Test,
            _options.FramePositiveWeight,
            _options.OnsetPositiveWeight,
            validation.FrameThreshold,
            validation.OnsetThreshold);

        return new TrainingReport
        {
            Training = Metrics.Evaluate(_model, split.Training, _options.FramePositiveWeight, _options.OnsetPositiveWeight, validation.FrameThreshold, validation.OnsetThreshold),
            Validation = validation,
            Test = test,
            Epochs = Math.Max(1, bestEpoch),
            BestEpoch = bestEpoch,
            Elapsed = stopwatch.Elapsed
        };
    }

    private static double Score(MetricSet metrics)
        => metrics.FrameF1 + metrics.OnsetF1 - metrics.OnsetPitchSemitoneMae * 0.02;

    private ModelGradients ComputeGradients(TrainingExample example)
    {
        var selectedNotes = SelectNotes(example);
        var gradients = _model.CreateGradients();
        var normalizer = Math.Max(1.0, example.TimeSteps * selectedNotes.Length);
        var templateScores = _model.CalculateTemplateScores(example.Features);

        foreach (var note in selectedNotes)
            AccumulatePitchGradients(example, note, normalizer, gradients, templateScores);

        return gradients;
    }

    private void LearnSpectralTemplates(IReadOnlyList<TrainingExample> examples)
    {
        var noteCount = _model.NoteCount;
        var sums = new double[noteCount * noteCount];
        var counts = new int[noteCount];
        var global = new double[noteCount];
        var globalCount = 0;

        foreach (var example in examples)
        {
            for (var time = 0; time < example.TimeSteps; time++)
            {
                var activeNote = -1;
                var activeCount = 0;
                for (var note = 0; note < noteCount; note++)
                {
                    if (example.FrameLabels[time, note] <= 0.5)
                        continue;
                    activeNote = note;
                    activeCount++;
                }
                if (activeCount != 1)
                    continue;

                counts[activeNote]++;
                globalCount++;
                for (var bin = 0; bin < noteCount; bin++)
                {
                    var value = example.Features[time, bin];
                    sums[activeNote * noteCount + bin] += value;
                    global[bin] += value;
                }
            }
        }

        var learned = 0;
        for (var note = 0; note < noteCount; note++)
        {
            if (counts[note] < 1)
                continue;
            var offset = note * noteCount;
            var norm = 0.0;
            for (var bin = 0; bin < noteCount; bin++)
            {
                var positiveMean = sums[offset + bin] / counts[note];
                var backgroundMean = global[bin] / Math.Max(1, globalCount);
                var value = positiveMean - 0.35 * backgroundMean;
                _model.SpectralTemplates[offset + bin] = value;
                norm += value * value;
            }
            norm = Math.Sqrt(norm);
            if (norm <= 1e-9)
                continue;
            for (var bin = 0; bin < noteCount; bin++)
                _model.SpectralTemplates[offset + bin] /= norm;
            learned++;
        }
        Console.WriteLine($"Learned spectral templates for {learned}/{noteCount} MIDI notes from monophonic training frames.");
    }

    private void AccumulatePitchGradients(
        TrainingExample example,
        int note,
        double normalizer,
        ModelGradients gradients,
        double[,] templateScores)
    {
        var timeSteps = example.TimeSteps;
        var hiddenSize = _model.HiddenSize;
        var inputSize = _model.InputSize;
        var pitchInputs = _model.BuildPitchInputs(example.Features, note, templateScores);
        var hidden = new double[timeSteps * hiddenSize];
        var cell = new double[timeSteps * hiddenSize];
        var gates = new double[timeSteps * LstmOnsetsFramesModel.GateCount * hiddenSize];
        var frameProbabilities = new double[timeSteps];
        var onsetProbabilities = new double[timeSteps];

        for (var time = 0; time < timeSteps; time++)
        {
            var stateOffset = time * hiddenSize;
            var previousOffset = (time - 1) * hiddenSize;
            var gateTimeOffset = time * LstmOnsetsFramesModel.GateCount * hiddenSize;

            for (var gate = 0; gate < LstmOnsetsFramesModel.GateCount; gate++)
            {
                for (var h = 0; h < hiddenSize; h++)
                {
                    var gateIndex = _model.GateOffset(gate, h);
                    var sum = _model.LstmBiases[gateIndex];
                    var inputWeightOffset = gateIndex * inputSize;
                    for (var input = 0; input < inputSize; input++)
                        sum += _model.InputWeights[inputWeightOffset + input] * pitchInputs[time, input];
                    if (time > 0)
                    {
                        var recurrentOffset = gateIndex * hiddenSize;
                        for (var previous = 0; previous < hiddenSize; previous++)
                            sum += _model.RecurrentWeights[recurrentOffset + previous] * hidden[previousOffset + previous];
                    }
                    gates[gateTimeOffset + gateIndex] = gate == 2 ? Math.Tanh(sum) : LstmOnsetsFramesModel.Sigmoid(sum);
                }
            }

            for (var h = 0; h < hiddenSize; h++)
            {
                var inputGate = gates[gateTimeOffset + _model.GateOffset(0, h)];
                var forgetGate = gates[gateTimeOffset + _model.GateOffset(1, h)];
                var candidate = gates[gateTimeOffset + _model.GateOffset(2, h)];
                var outputGate = gates[gateTimeOffset + _model.GateOffset(3, h)];
                var previousCell = time == 0 ? 0.0 : cell[previousOffset + h];
                cell[stateOffset + h] = forgetGate * previousCell + inputGate * candidate;
                hidden[stateOffset + h] = outputGate * Math.Tanh(cell[stateOffset + h]);
            }

            var onsetLogit = _model.OnsetOutputBias[0] + _model.OnsetTemplateDeltaWeight[0] * pitchInputs[time, 1];
            var frameLogit = _model.FrameOutputBias[0] + _model.FrameTemplateWeight[0] * pitchInputs[time, 0];
            for (var h = 0; h < hiddenSize; h++)
            {
                onsetLogit += _model.OnsetOutputWeights[h] * hidden[stateOffset + h];
                frameLogit += _model.FrameOutputWeights[h] * hidden[stateOffset + h];
            }
            var onset = LstmOnsetsFramesModel.Sigmoid(onsetLogit);
            onsetProbabilities[time] = onset;
            frameProbabilities[time] = LstmOnsetsFramesModel.Sigmoid(frameLogit + _model.FrameOnsetWeight[0] * onset);
        }

        var nextHiddenGradient = new double[hiddenSize];
        var nextCellGradient = new double[hiddenSize];
        var previousHiddenGradient = new double[hiddenSize];
        var previousCellGradient = new double[hiddenSize];
        var gateGradients = new double[LstmOnsetsFramesModel.GateCount * hiddenSize];

        for (var time = timeSteps - 1; time >= 0; time--)
        {
            Array.Clear(previousHiddenGradient);
            Array.Clear(previousCellGradient);
            Array.Clear(gateGradients);
            var stateOffset = time * hiddenSize;
            var previousOffset = (time - 1) * hiddenSize;
            var gateTimeOffset = time * LstmOnsetsFramesModel.GateCount * hiddenSize;
            var frameTarget = example.FrameLabels[time, note];
            var onsetTarget = example.OnsetLabels[time, note];
            var frameWeight = frameTarget > 0.5 ? _options.FramePositiveWeight : 1.0;
            var onsetWeight = onsetTarget > 0.5 ? _options.OnsetPositiveWeight : 1.0;
            var frameGradient = (frameProbabilities[time] - frameTarget) * frameWeight / normalizer;
            var onset = onsetProbabilities[time];
            var onsetGradient = (onset - onsetTarget) * onsetWeight / normalizer
                + frameGradient * _model.FrameOnsetWeight[0] * onset * (1.0 - onset);

            gradients.FrameOutputBias[0] += frameGradient;
            gradients.OnsetOutputBias[0] += onsetGradient;
            gradients.FrameOnsetWeight[0] += frameGradient * onset;
            gradients.FrameTemplateWeight[0] += frameGradient * pitchInputs[time, 0];
            gradients.OnsetTemplateDeltaWeight[0] += onsetGradient * pitchInputs[time, 1];

            for (var h = 0; h < hiddenSize; h++)
            {
                var hiddenValue = hidden[stateOffset + h];
                gradients.FrameOutputWeights[h] += frameGradient * hiddenValue;
                gradients.OnsetOutputWeights[h] += onsetGradient * hiddenValue;

                var hiddenGradient = nextHiddenGradient[h]
                    + frameGradient * _model.FrameOutputWeights[h]
                    + onsetGradient * _model.OnsetOutputWeights[h];
                var cellValue = cell[stateOffset + h];
                var tanhCell = Math.Tanh(cellValue);
                var outputGate = gates[gateTimeOffset + _model.GateOffset(3, h)];
                var cellGradient = nextCellGradient[h] + hiddenGradient * outputGate * (1.0 - tanhCell * tanhCell);
                var inputGate = gates[gateTimeOffset + _model.GateOffset(0, h)];
                var forgetGate = gates[gateTimeOffset + _model.GateOffset(1, h)];
                var candidate = gates[gateTimeOffset + _model.GateOffset(2, h)];
                var previousCell = time == 0 ? 0.0 : cell[previousOffset + h];

                gateGradients[_model.GateOffset(0, h)] = cellGradient * candidate * inputGate * (1.0 - inputGate);
                gateGradients[_model.GateOffset(1, h)] = cellGradient * previousCell * forgetGate * (1.0 - forgetGate);
                gateGradients[_model.GateOffset(2, h)] = cellGradient * inputGate * (1.0 - candidate * candidate);
                gateGradients[_model.GateOffset(3, h)] = hiddenGradient * tanhCell * outputGate * (1.0 - outputGate);
                previousCellGradient[h] = cellGradient * forgetGate;
            }

            for (var gate = 0; gate < LstmOnsetsFramesModel.GateCount; gate++)
            {
                for (var h = 0; h < hiddenSize; h++)
                {
                    var gateIndex = _model.GateOffset(gate, h);
                    var gateGradient = gateGradients[gateIndex];
                    gradients.LstmBiases[gateIndex] += gateGradient;
                    var inputWeightOffset = gateIndex * inputSize;
                    for (var input = 0; input < inputSize; input++)
                        gradients.InputWeights[inputWeightOffset + input] += gateGradient * pitchInputs[time, input];

                    var recurrentOffset = gateIndex * hiddenSize;
                    for (var previous = 0; previous < hiddenSize; previous++)
                    {
                        if (time > 0)
                            gradients.RecurrentWeights[recurrentOffset + previous] += gateGradient * hidden[previousOffset + previous];
                        previousHiddenGradient[previous] += gateGradient * _model.RecurrentWeights[recurrentOffset + previous];
                    }
                }
            }

            (nextHiddenGradient, previousHiddenGradient) = (previousHiddenGradient, nextHiddenGradient);
            (nextCellGradient, previousCellGradient) = (previousCellGradient, nextCellGradient);
        }
    }

    private int[] SelectNotes(TrainingExample example)
    {
        var positives = new List<int>();
        for (var note = 0; note < example.NoteCount; note++)
        {
            for (var time = 0; time < example.TimeSteps; time++)
            {
                if (example.FrameLabels[time, note] <= 0.5)
                    continue;
                positives.Add(note);
                break;
            }
        }

        var selected = new HashSet<int>(positives);
        var targetNegatives = Math.Max(4, positives.Count * _options.NegativeSequencesPerPositive);
        var hardOffsets = new[] { 12, 19, 24, 28, 31, 36, -12, -19, -24, 1, -1, 2, -2 };
        foreach (var offset in hardOffsets)
        {
            foreach (var positive in positives)
            {
                if (selected.Count - positives.Count >= targetNegatives)
                    break;
                var candidate = positive + offset;
                if (candidate >= 0 && candidate < example.NoteCount)
                    selected.Add(candidate);
            }
        }

        while (selected.Count - positives.Count < targetNegatives && selected.Count < example.NoteCount)
            selected.Add(_samplingRandom.Next(example.NoteCount));

        return selected.ToArray();
    }

    private static void Shuffle<T>(T[] values, Random random)
    {
        for (var i = values.Length - 1; i > 0; i--)
        {
            var other = random.Next(i + 1);
            (values[i], values[other]) = (values[other], values[i]);
        }
    }
}
