namespace ModelClasses;

public sealed class TranscriptionPrediction
{
    public double[,] FrameProbabilities { get; }
    public double[,] OnsetProbabilities { get; }

    public TranscriptionPrediction(double[,] frameProbabilities, double[,] onsetProbabilities)
    {
        FrameProbabilities = frameProbabilities;
        OnsetProbabilities = onsetProbabilities;
    }
}

public sealed class LstmOnsetsFramesModel
{
    public const int GateCount = 4;

    public ModelOptions Options { get; }
    public int NoteCount => Options.MidiMax - Options.MidiMin + 1;
    public int InputSize => Options.InputSize;
    public int HiddenSize => Options.HiddenSize;

    // Gate order is input, forget, candidate, output. The pitch-shared LSTM
    // uses one set of temporal weights for every MIDI note.
    public double[] InputWeights { get; }
    public double[] RecurrentWeights { get; }
    public double[] LstmBiases { get; }
    public double[] FrameOutputWeights { get; }
    public double[] FrameOutputBias { get; }
    public double[] OnsetOutputWeights { get; }
    public double[] OnsetOutputBias { get; }
    public double[] FrameOnsetWeight { get; }
    public double[] FrameTemplateWeight { get; }
    public double[] OnsetTemplateDeltaWeight { get; }
    public double[] SpectralTemplates { get; }

    private LstmOnsetsFramesModel(ModelOptions options)
    {
        Options = options;
        InputWeights = new double[GateCount * HiddenSize * InputSize];
        RecurrentWeights = new double[GateCount * HiddenSize * HiddenSize];
        LstmBiases = new double[GateCount * HiddenSize];
        FrameOutputWeights = new double[HiddenSize];
        FrameOutputBias = new double[1];
        OnsetOutputWeights = new double[HiddenSize];
        OnsetOutputBias = new double[1];
        FrameOnsetWeight = new double[1];
        FrameTemplateWeight = new double[1];
        OnsetTemplateDeltaWeight = new double[1];
        SpectralTemplates = new double[NoteCount * NoteCount];
    }

    public static LstmOnsetsFramesModel Create(ModelOptions options, int seed)
    {
        if (options.InputSize < 14)
            throw new ArgumentOutOfRangeException(nameof(options.InputSize), "The model requires at least 14 harmonic-context inputs.");
        if (options.HiddenSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(options.HiddenSize));

        var model = new LstmOnsetsFramesModel(options);
        var rng = new Random(seed);
        InitializeSmall(model.InputWeights, rng);
        InitializeSmall(model.RecurrentWeights, rng);
        InitializeSmall(model.FrameOutputWeights, rng);
        InitializeSmall(model.OnsetOutputWeights, rng);

        for (var hidden = 0; hidden < model.HiddenSize; hidden++)
        {
            model.LstmBiases[model.GateOffset(gate: 0, hidden)] = 1.0;
            model.LstmBiases[model.GateOffset(gate: 1, hidden)] = 0.5;
            model.LstmBiases[model.GateOffset(gate: 3, hidden)] = 1.0;
        }

        // Begin near a useful log-frequency detector, then let BPTT learn the
        // harmonic and temporal combinations instead of starting from noise.
        model.InputWeights[model.GateOffset(2, 0) * model.InputSize] = 1.0;
        model.FrameOutputWeights[0] = 1.5;
        if (model.HiddenSize > 1)
        {
            model.InputWeights[model.GateOffset(2, 1) * model.InputSize + 1] = 1.25;
            model.OnsetOutputWeights[1] = 1.75;
        }
        if (model.HiddenSize > 2)
        {
            model.InputWeights[model.GateOffset(2, 2) * model.InputSize + 4] = 0.75;
            model.FrameOutputWeights[2] = 0.5;
        }
        if (model.HiddenSize > 3)
        {
            model.InputWeights[model.GateOffset(2, 3) * model.InputSize + 6] = 0.75;
            model.FrameOutputWeights[3] = 0.5;
        }
        if (model.HiddenSize > 4)
        {
            model.InputWeights[model.GateOffset(2, 4) * model.InputSize + 11] = 1.0;
            model.FrameOutputWeights[4] = 0.75;
        }

        model.FrameOutputBias[0] = -1.25;
        model.OnsetOutputBias[0] = -2.25;
        model.FrameOnsetWeight[0] = 0.5;
        model.FrameTemplateWeight[0] = 1.0;
        model.OnsetTemplateDeltaWeight[0] = 0.75;
        InitializeHarmonicTemplates(model);
        return model;
    }

    public TranscriptionPrediction Predict(double[,] features)
    {
        var timeSteps = features.GetLength(0);
        if (features.GetLength(1) < NoteCount)
            throw new ArgumentException($"Expected at least {NoteCount} feature bins.", nameof(features));

        var frames = new double[timeSteps, NoteCount];
        var onsets = new double[timeSteps, NoteCount];
        var hidden = new double[HiddenSize];
        var cell = new double[HiddenSize];
        var nextHidden = new double[HiddenSize];
        var nextCell = new double[HiddenSize];
        var input = new double[InputSize];
        var gates = new double[GateCount * HiddenSize];
        var framePeaks = CalculateFramePeaks(features, NoteCount);
        var templateScores = CalculateTemplateScores(features);

        for (var note = 0; note < NoteCount; note++)
        {
            Array.Clear(hidden);
            Array.Clear(cell);

            for (var time = 0; time < timeSteps; time++)
            {
                FillPitchInput(features, templateScores, framePeaks, time, note, input);
                Step(input, hidden, cell, nextHidden, nextCell, gates);

                var onsetLogit = OnsetOutputBias[0] + OnsetTemplateDeltaWeight[0] * input[1];
                for (var h = 0; h < HiddenSize; h++)
                    onsetLogit += OnsetOutputWeights[h] * nextHidden[h];
                var onset = Sigmoid(onsetLogit);

                var frameLogit = FrameOutputBias[0] + FrameOnsetWeight[0] * onset + FrameTemplateWeight[0] * input[0];
                for (var h = 0; h < HiddenSize; h++)
                    frameLogit += FrameOutputWeights[h] * nextHidden[h];

                frames[time, note] = Sigmoid(frameLogit);
                onsets[time, note] = onset;
                (hidden, nextHidden) = (nextHidden, hidden);
                (cell, nextCell) = (nextCell, cell);
            }
        }

        return new TranscriptionPrediction(frames, onsets);
    }

    public double[,] BuildPitchInputs(double[,] features, int note, double[,]? templateScores = null)
    {
        if (note < 0 || note >= NoteCount)
            throw new ArgumentOutOfRangeException(nameof(note));

        var timeSteps = features.GetLength(0);
        var inputs = new double[timeSteps, InputSize];
        var framePeaks = CalculateFramePeaks(features, NoteCount);
        templateScores ??= CalculateTemplateScores(features);
        var scratch = new double[InputSize];
        for (var time = 0; time < timeSteps; time++)
        {
            FillPitchInput(features, templateScores, framePeaks, time, note, scratch);
            for (var input = 0; input < InputSize; input++)
                inputs[time, input] = scratch[input];
        }
        return inputs;
    }

    public double[,] CalculateTemplateScores(double[,] features)
    {
        var timeSteps = features.GetLength(0);
        var scores = new double[timeSteps, NoteCount];
        for (var time = 0; time < timeSteps; time++)
        {
            var featureNorm = 0.0;
            for (var bin = 0; bin < NoteCount; bin++)
                featureNorm += features[time, bin] * features[time, bin];
            featureNorm = Math.Sqrt(featureNorm) + 1e-6;

            for (var note = 0; note < NoteCount; note++)
            {
                var dot = 0.0;
                var templateOffset = note * NoteCount;
                for (var bin = 0; bin < NoteCount; bin++)
                    dot += SpectralTemplates[templateOffset + bin] * features[time, bin];
                scores[time, note] = Math.Clamp(dot / featureNorm * 4.0, -4.0, 4.0);
            }
        }
        return scores;
    }

    public void Step(
        IReadOnlyList<double> input,
        IReadOnlyList<double> previousHidden,
        IReadOnlyList<double> previousCell,
        double[] hidden,
        double[] cell,
        double[] gates)
    {
        for (var gate = 0; gate < GateCount; gate++)
        {
            for (var h = 0; h < HiddenSize; h++)
            {
                var gateIndex = GateOffset(gate, h);
                var sum = LstmBiases[gateIndex];
                var inputOffset = gateIndex * InputSize;
                for (var i = 0; i < InputSize; i++)
                    sum += InputWeights[inputOffset + i] * input[i];
                var recurrentOffset = gateIndex * HiddenSize;
                for (var previous = 0; previous < HiddenSize; previous++)
                    sum += RecurrentWeights[recurrentOffset + previous] * previousHidden[previous];

                gates[gateIndex] = gate == 2 ? Math.Tanh(sum) : Sigmoid(sum);
            }
        }

        for (var h = 0; h < HiddenSize; h++)
        {
            var inputGate = gates[GateOffset(0, h)];
            var forgetGate = gates[GateOffset(1, h)];
            var candidate = gates[GateOffset(2, h)];
            var outputGate = gates[GateOffset(3, h)];
            cell[h] = forgetGate * previousCell[h] + inputGate * candidate;
            hidden[h] = outputGate * Math.Tanh(cell[h]);
        }
    }

    public int GateOffset(int gate, int hidden) => gate * HiddenSize + hidden;

    public void CopyParametersFrom(LstmOnsetsFramesModel source)
    {
        if (source.InputSize != InputSize || source.HiddenSize != HiddenSize || source.NoteCount != NoteCount)
            throw new ArgumentException("Model shapes do not match.", nameof(source));

        Copy(source.InputWeights, InputWeights);
        Copy(source.RecurrentWeights, RecurrentWeights);
        Copy(source.LstmBiases, LstmBiases);
        Copy(source.FrameOutputWeights, FrameOutputWeights);
        Copy(source.FrameOutputBias, FrameOutputBias);
        Copy(source.OnsetOutputWeights, OnsetOutputWeights);
        Copy(source.OnsetOutputBias, OnsetOutputBias);
        Copy(source.FrameOnsetWeight, FrameOnsetWeight);
        Copy(source.FrameTemplateWeight, FrameTemplateWeight);
        Copy(source.OnsetTemplateDeltaWeight, OnsetTemplateDeltaWeight);
        Copy(source.SpectralTemplates, SpectralTemplates);
    }

    public static double Sigmoid(double value)
    {
        if (value >= 0.0)
        {
            var exponential = Math.Exp(-value);
            return 1.0 / (1.0 + exponential);
        }

        var exp = Math.Exp(value);
        return exp / (1.0 + exp);
    }

    private void FillPitchInput(double[,] features, double[,] templateScores, double[] framePeaks, int time, int note, double[] input)
    {
        Array.Clear(input);
        var templateScore = templateScores[time, note];
        var previousTemplateScore = time == 0 ? templateScore : templateScores[time - 1, note];
        var energy = Feature(features, time, note);
        var positiveDelta = Math.Max(0.0, templateScore - previousTemplateScore);

        var localMean = 0.0;
        var localCount = 0;
        for (var offset = -2; offset <= 2; offset++)
        {
            if (offset == 0 || note + offset < 0 || note + offset >= NoteCount)
                continue;
            localMean += Feature(features, time, note + offset);
            localCount++;
        }
        localMean /= Math.Max(1, localCount);

        var lowerOne = FeatureOrFloor(features, time, note - 12);
        var lowerTwo = FeatureOrFloor(features, time, note - 24);
        var lowerPeak = Math.Max(lowerOne, lowerTwo);
        var upperOne = FeatureOrFloor(features, time, note + 12);
        var upperFifth = FeatureOrFloor(features, time, note + 19);
        var upperTwo = FeatureOrFloor(features, time, note + 24);
        var upperThird = FeatureOrFloor(features, time, note + 28);
        var upperFourth = FeatureOrFloor(features, time, note + 31);
        var upperThree = FeatureOrFloor(features, time, note + 36);
        var upperMean = (upperOne + upperFifth + upperTwo + upperThird + upperFourth + upperThree) / 6.0;
        var harmonicSalience = 0.8 * energy
            + 0.5 * upperOne
            + 0.35 * upperFifth
            + 0.25 * upperTwo
            + 0.15 * upperThird
            + 0.1 * upperFourth
            + 0.08 * upperThree
            - 0.65 * lowerOne
            - 0.3 * lowerTwo;

        input[0] = templateScore;
        input[1] = positiveDelta;
        input[2] = Math.Clamp(templateScore - previousTemplateScore, -4.0, 4.0);
        input[3] = energy;
        input[4] = Math.Clamp(energy - localMean, -4.0, 4.0);
        input[5] = lowerPeak;
        input[6] = Math.Clamp(energy - lowerPeak, -4.0, 4.0);
        input[7] = upperOne;
        input[8] = upperFifth;
        input[9] = upperTwo;
        input[10] = upperMean;
        input[11] = Math.Clamp(harmonicSalience, -4.0, 4.0);
        input[12] = Math.Clamp(energy - framePeaks[time], -4.0, 0.0);
        input[13] = Math.Clamp(upperMean - lowerPeak, -4.0, 4.0);
    }

    private double FeatureOrFloor(double[,] features, int time, int note)
        => note >= 0 && note < NoteCount ? Feature(features, time, note) : 0.0;

    private static double Feature(double[,] features, int time, int feature)
        => features[time, feature];

    private static double[] CalculateFramePeaks(double[,] features, int noteCount)
    {
        var peaks = new double[features.GetLength(0)];
        for (var time = 0; time < peaks.Length; time++)
        {
            var peak = double.NegativeInfinity;
            for (var note = 0; note < noteCount; note++)
                peak = Math.Max(peak, features[time, note]);
            peaks[time] = peak;
        }
        return peaks;
    }

    private static void InitializeSmall(double[] values, Random random)
    {
        for (var i = 0; i < values.Length; i++)
            values[i] = (random.NextDouble() * 2.0 - 1.0) * 0.03;
    }

    private static void InitializeHarmonicTemplates(LstmOnsetsFramesModel model)
    {
        var harmonicOffsets = new[] { 0, 12, 19, 24, 28, 31, 36 };
        var harmonicWeights = new[] { 1.0, 0.6, 0.4, 0.3, 0.2, 0.15, 0.1 };
        for (var note = 0; note < model.NoteCount; note++)
        {
            var norm = 0.0;
            for (var index = 0; index < harmonicOffsets.Length; index++)
            {
                var bin = note + harmonicOffsets[index];
                if (bin >= model.NoteCount)
                    continue;
                model.SpectralTemplates[note * model.NoteCount + bin] = harmonicWeights[index];
                norm += harmonicWeights[index] * harmonicWeights[index];
            }
            norm = Math.Sqrt(norm);
            for (var bin = 0; bin < model.NoteCount; bin++)
                model.SpectralTemplates[note * model.NoteCount + bin] /= Math.Max(1e-9, norm);
        }
    }

    private static void Copy(double[] source, double[] target)
        => Array.Copy(source, target, target.Length);
}
