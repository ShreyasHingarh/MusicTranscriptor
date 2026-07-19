using ModelClasses;

namespace ModelTrainer.Configuration;

public sealed class TrainingOptions
{
    public string DataRoot { get; set; } = "Data";
    public int MaxExamples { get; set; } = 600;
    public double ValidationFraction { get; set; } = 0.15;
    public double TestFraction { get; set; } = 0.15;
    public int Seed { get; set; } = 1337;
    public bool RunSmokeBenchmark { get; set; } = true;
    public string? InitialWeightsPath { get; set; }
    public FeatureOptions Features { get; set; } = new();
    public LabelOptions Labels { get; set; } = new();
    public ModelOptions Model { get; set; } = new();
    public TrainerOptions Training { get; set; } = new();
    public ExportOptions Export { get; set; } = new();

    public static TrainingOptions FromArgs(string[] args)
    {
        var options = new TrainingOptions();

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i].Trim();
            string? next = i + 1 < args.Length ? args[i + 1] : null;

            if (arg == "--data" && next != null) { options.DataRoot = next; i++; }
            else if (arg == "--max-examples" && int.TryParse(next, out var max)) { options.MaxExamples = max; i++; }
            else if (arg == "--epochs" && int.TryParse(next, out var epochs)) { options.Training.Epochs = epochs; i++; }
            else if (arg == "--learning-rate" && double.TryParse(next, out var lr)) { options.Training.LearningRate = lr; i++; }
            else if (arg == "--hidden-size" && int.TryParse(next, out var hidden)) { options.Model.HiddenSize = hidden; i++; }
            else if (arg == "--seed" && int.TryParse(next, out var seed)) { options.Seed = seed; i++; }
            else if (arg == "--patience" && int.TryParse(next, out var patience)) { options.Training.EarlyStoppingPatience = patience; i++; }
            else if (arg == "--negative-ratio" && int.TryParse(next, out var negatives)) { options.Training.NegativeSequencesPerPositive = negatives; i++; }
            else if (arg == "--chord-multiplier" && int.TryParse(next, out var chordMultiplier)) { options.Training.ChordExampleMultiplier = chordMultiplier; i++; }
            else if (arg == "--frame-weight" && double.TryParse(next, out var frameWeight)) { options.Training.FramePositiveWeight = frameWeight; i++; }
            else if (arg == "--onset-weight" && double.TryParse(next, out var onsetWeight)) { options.Training.OnsetPositiveWeight = onsetWeight; i++; }
            else if (arg == "--no-smoke") { options.RunSmokeBenchmark = false; }
            else if (arg == "--export-loss" && double.TryParse(next, out var loss)) { options.Export.MaxValidationLoss = loss; i++; }
            else if (arg == "--export-semitones" && double.TryParse(next, out var semitones)) { options.Export.MaxValidationSemitoneError = semitones; i++; }
            else if (arg == "--output" && next != null) { options.Export.OutputPath = next; i++; }
            else if (arg == "--initial-weights" && next != null) { options.InitialWeightsPath = next; i++; }
        }

        return options;
    }
}

public sealed class LabelOptions
{
    public int MidiMin { get; set; } = 21;
    public int MidiMax { get; set; } = 108;
    public double OnsetToleranceSeconds { get; set; } = 0.025;
}

public sealed class TrainerOptions
{
    public int Epochs { get; set; } = 18;
    public double LearningRate { get; set; } = 0.001;
    public double FramePositiveWeight { get; set; } = 8.0;
    public double OnsetPositiveWeight { get; set; } = 20.0;
    public double GradientClip { get; set; } = 5.0;
    public double WeightDecay { get; set; } = 0.00001;
    public int NegativeSequencesPerPositive { get; set; } = 5;
    public int ChordExampleMultiplier { get; set; } = 1;
    public int EarlyStoppingPatience { get; set; } = 6;
    public int ProgressEveryExamples { get; set; } = 50;
}

public sealed class ExportOptions
{
    public string OutputPath { get; set; } = Path.Combine("Output", "lstm_onsets_frames_weights.json");
    public double MaxValidationLoss { get; set; } = 0.20;
    public double MaxValidationSemitoneError { get; set; } = 6.0;
}


