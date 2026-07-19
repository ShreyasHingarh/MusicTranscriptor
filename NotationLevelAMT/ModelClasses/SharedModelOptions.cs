namespace ModelClasses;

public sealed class FeatureOptions
{
    public int AnalysisSampleRate { get; set; } = 16000;
    public int WindowSize { get; set; } = 4096;
    public int HopSize { get; set; } = 512;
    public int MidiMin { get; set; } = 21;
    public int MidiMax { get; set; } = 108;
    public bool IncludeDeltaFeatures { get; set; } = true;
}

public sealed class ModelOptions
{
    public int MidiMin { get; set; } = 21;
    public int MidiMax { get; set; } = 108;
    public int FeatureBins => MidiMax - MidiMin + 1;
    public int InputSize { get; set; } = 14;
    public int HiddenSize { get; set; } = 10;
    public string ModelType { get; set; } = "pitch-shared-lstm-onsets-frames-v2";
}
