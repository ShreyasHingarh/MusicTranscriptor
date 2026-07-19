namespace ModelTrainer.Training;

public sealed class MetricSet
{
    public double FrameLoss { get; init; }
    public double OnsetLoss { get; init; }
    public double TotalLoss => FrameLoss + OnsetLoss;
    public double FramePrecision { get; init; }
    public double FrameRecall { get; init; }
    public double FrameF1 { get; init; }
    public double FrameThreshold { get; init; } = 0.5;
    public double OnsetPrecision { get; init; }
    public double OnsetRecall { get; init; }
    public double OnsetF1 { get; init; }
    public double OnsetThreshold { get; init; } = 0.5;
    public double OnsetPitchFrequencyMaeHz { get; init; }
    public double OnsetPitchSemitoneMae { get; init; }
    public double ExactPitchAccuracy { get; init; }
    public double WithinOneSemitoneAccuracy { get; init; }
    public int PitchComparisons { get; init; }
}

public sealed class TrainingReport
{
    public MetricSet Training { get; init; } = new();
    public MetricSet Validation { get; init; } = new();
    public MetricSet Test { get; init; } = new();
    public int Epochs { get; init; }
    public int BestEpoch { get; init; }
    public TimeSpan Elapsed { get; init; }
}


