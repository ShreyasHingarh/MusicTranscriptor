namespace ModelClasses;

public sealed class ModelWeightsDto
{
    public string ModelType { get; set; } = "";
    public int MidiMin { get; set; }
    public int MidiMax { get; set; }
    public int FeatureBins { get; set; }
    public int InputSize { get; set; }
    public int HiddenSize { get; set; }
    public int AnalysisSampleRate { get; set; } = 16000;
    public int WindowSize { get; set; } = 4096;
    public int HopSize { get; set; } = 512;
    public bool IncludeDeltaFeatures { get; set; } = true;
    public double[] InputWeights { get; set; } = Array.Empty<double>();
    public double[] RecurrentWeights { get; set; } = Array.Empty<double>();
    public double[] LstmBiases { get; set; } = Array.Empty<double>();
    public double[] FrameOutputWeights { get; set; } = Array.Empty<double>();
    public double[] FrameOutputBias { get; set; } = Array.Empty<double>();
    public double[] OnsetOutputWeights { get; set; } = Array.Empty<double>();
    public double[] OnsetOutputBias { get; set; } = Array.Empty<double>();
    public double[] FrameOnsetWeight { get; set; } = Array.Empty<double>();
    public double[] FrameTemplateWeight { get; set; } = Array.Empty<double>();
    public double[] OnsetTemplateDeltaWeight { get; set; } = Array.Empty<double>();
    public double[] SpectralTemplates { get; set; } = Array.Empty<double>();
    public Dictionary<string, object> TrainingMetadata { get; set; } = new();

    public static ModelWeightsDto FromModel(LstmOnsetsFramesModel model, FeatureOptions? features = null)
    {
        features ??= new FeatureOptions
        {
            MidiMin = model.Options.MidiMin,
            MidiMax = model.Options.MidiMax
        };

        return new ModelWeightsDto
        {
            ModelType = model.Options.ModelType,
            MidiMin = model.Options.MidiMin,
            MidiMax = model.Options.MidiMax,
            FeatureBins = model.Options.FeatureBins,
            InputSize = model.InputSize,
            HiddenSize = model.HiddenSize,
            AnalysisSampleRate = features.AnalysisSampleRate,
            WindowSize = features.WindowSize,
            HopSize = features.HopSize,
            IncludeDeltaFeatures = features.IncludeDeltaFeatures,
            InputWeights = model.InputWeights.ToArray(),
            RecurrentWeights = model.RecurrentWeights.ToArray(),
            LstmBiases = model.LstmBiases.ToArray(),
            FrameOutputWeights = model.FrameOutputWeights.ToArray(),
            FrameOutputBias = model.FrameOutputBias.ToArray(),
            OnsetOutputWeights = model.OnsetOutputWeights.ToArray(),
            OnsetOutputBias = model.OnsetOutputBias.ToArray(),
            FrameOnsetWeight = model.FrameOnsetWeight.ToArray(),
            FrameTemplateWeight = model.FrameTemplateWeight.ToArray(),
            OnsetTemplateDeltaWeight = model.OnsetTemplateDeltaWeight.ToArray(),
            SpectralTemplates = model.SpectralTemplates.ToArray()
        };
    }

    public LstmOnsetsFramesModel CreateModel()
    {
        if (!string.Equals(ModelType, "pitch-shared-lstm-onsets-frames-v2", StringComparison.Ordinal))
            throw new InvalidDataException($"Unsupported model type '{ModelType}'. Retrain the model to create v2 LSTM weights.");

        var model = LstmOnsetsFramesModel.Create(new ModelOptions
        {
            MidiMin = MidiMin,
            MidiMax = MidiMax,
            InputSize = InputSize,
            HiddenSize = HiddenSize,
            ModelType = ModelType
        }, seed: 0);

        Copy(InputWeights, model.InputWeights, nameof(InputWeights));
        Copy(RecurrentWeights, model.RecurrentWeights, nameof(RecurrentWeights));
        Copy(LstmBiases, model.LstmBiases, nameof(LstmBiases));
        Copy(FrameOutputWeights, model.FrameOutputWeights, nameof(FrameOutputWeights));
        Copy(FrameOutputBias, model.FrameOutputBias, nameof(FrameOutputBias));
        Copy(OnsetOutputWeights, model.OnsetOutputWeights, nameof(OnsetOutputWeights));
        Copy(OnsetOutputBias, model.OnsetOutputBias, nameof(OnsetOutputBias));
        Copy(FrameOnsetWeight, model.FrameOnsetWeight, nameof(FrameOnsetWeight));
        Copy(FrameTemplateWeight, model.FrameTemplateWeight, nameof(FrameTemplateWeight));
        Copy(OnsetTemplateDeltaWeight, model.OnsetTemplateDeltaWeight, nameof(OnsetTemplateDeltaWeight));
        Copy(SpectralTemplates, model.SpectralTemplates, nameof(SpectralTemplates));
        return model;
    }

    public FeatureOptions CreateFeatureOptions()
        => new()
        {
            AnalysisSampleRate = AnalysisSampleRate,
            WindowSize = WindowSize,
            HopSize = HopSize,
            MidiMin = MidiMin,
            MidiMax = MidiMax,
            IncludeDeltaFeatures = IncludeDeltaFeatures
        };

    private static void Copy(double[] source, double[] target, string name)
    {
        if (source.Length != target.Length)
            throw new InvalidDataException($"Model array {name} has length {source.Length}; expected {target.Length}.");
        Array.Copy(source, target, target.Length);
    }
}
