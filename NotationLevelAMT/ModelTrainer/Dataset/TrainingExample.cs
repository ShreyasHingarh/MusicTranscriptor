namespace ModelTrainer.Dataset;

public sealed class TrainingExample
{
    public string Name { get; }
    public string Category { get; }
    public double[,] Features { get; }
    public double[,] FrameLabels { get; }
    public double[,] OnsetLabels { get; }
    public double HopSeconds { get; }

    public int TimeSteps => Features.GetLength(0);
    public int FeatureCount => Features.GetLength(1);
    public int NoteCount => FrameLabels.GetLength(1);

    public TrainingExample(string name, string category, double[,] features, double[,] frameLabels, double[,] onsetLabels, double hopSeconds)
    {
        Name = name;
        Category = category;
        Features = features;
        FrameLabels = frameLabels;
        OnsetLabels = onsetLabels;
        HopSeconds = hopSeconds;
    }
}


