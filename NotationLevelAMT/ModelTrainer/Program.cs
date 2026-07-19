using ModelTrainer.Benchmarks;
using ModelClasses;
using ModelTrainer.Configuration;
using ModelTrainer.Dataset;
using ModelTrainer.Export;
using ModelTrainer.Labels;
using ModelTrainer.Training;
using Newtonsoft.Json;

namespace ModelTrainer;

internal static class Program
{
    private static void Main(string[] args)
    {
        var options = TrainingOptions.FromArgs(args);

        Console.WriteLine("JazzNet transcription trainer");
        Console.WriteLine($"Data: {Path.GetFullPath(options.DataRoot)}");
        Console.WriteLine($"Max examples: {(options.MaxExamples <= 0 ? "all" : options.MaxExamples)}");
        Console.WriteLine($"Features: {options.Features.AnalysisSampleRate} Hz analysis, window={options.Features.WindowSize}, hop={options.Features.HopSize}");
        Console.WriteLine($"Model: shared LSTM, input={options.Model.InputSize}, hidden={options.Model.HiddenSize}");
        Console.WriteLine($"Training: epochs={options.Training.Epochs}, lr={options.Training.LearningRate}, frame/onset weights={options.Training.FramePositiveWeight}/{options.Training.OnsetPositiveWeight}, hard-negative ratio={options.Training.NegativeSequencesPerPositive}");
        Console.WriteLine();

        var pairs = JazzNetDatasetDiscovery.Discover(options.DataRoot, options.MaxExamples);
        if (pairs.Count == 0)
        {
            Console.WriteLine("No WAV/MIDI pairs were found. Expected WAV files plus matching MIDI files under Data\\midi\\midi.");
            Environment.ExitCode = 1;
            return;
        }

        var featureExtractor = new CqtFeatureExtractor(options.Features);
        var labelBuilder = new PianoRollLabelBuilder(options.Labels);
        var exampleBuilder = new TrainingExampleBuilder(featureExtractor, labelBuilder, options.Features, options.Labels);

        var examples = exampleBuilder.Build(pairs);
        var split = DatasetSplitter.Split(examples, options.ValidationFraction, options.TestFraction, options.Seed);

        Console.WriteLine($"Training examples: {split.Training.Count}");
        Console.WriteLine($"Validation examples: {split.Validation.Count}");
        Console.WriteLine($"Held-out test examples: {split.Test.Count}");
        Console.WriteLine();

        BenchmarkRunner.PrintFeatureBaseline(split.Test, options.Features.MidiMin);

        if (options.RunSmokeBenchmark)
            BenchmarkRunner.RunSmokeBenchmarks(split, options);

        var model = LoadInitialModel(options);
        var trainer = new OnsetsFramesTrainer(model, options.Training);
        var report = trainer.Train(split);

        BenchmarkRunner.PrintTemplateBaseline(model, split.Test);
        BenchmarkRunner.PrintFinalReport(report);
        BenchmarkRunner.PrintTestByCategory(model, split, options, report.Validation);

        if (report.Validation.FrameLoss <= options.Export.MaxValidationLoss &&
            report.Validation.OnsetPitchSemitoneMae <= options.Export.MaxValidationSemitoneError)
        {
            WeightExporter.Save(model, options, report, options.Export.OutputPath);
            Console.WriteLine($"Saved weights: {Path.GetFullPath(options.Export.OutputPath)}");
        }
        else
        {
            Console.WriteLine(
                $"Export skipped: validation frame loss {report.Validation.FrameLoss:0.0000} " +
                $"(maximum {options.Export.MaxValidationLoss:0.0000}), pitch MAE {report.Validation.OnsetPitchSemitoneMae:0.00} semitones " +
                $"(maximum {options.Export.MaxValidationSemitoneError:0.00}).");
        }
    }

    private static LstmOnsetsFramesModel LoadInitialModel(TrainingOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.InitialWeightsPath))
            return LstmOnsetsFramesModel.Create(options.Model, options.Seed);

        var path = Path.GetFullPath(options.InitialWeightsPath);
        var weights = JsonConvert.DeserializeObject<ModelWeightsDto>(File.ReadAllText(path))
            ?? throw new InvalidDataException($"Could not read initial model weights from {path}.");
        var model = weights.CreateModel();
        if (model.HiddenSize != options.Model.HiddenSize || model.InputSize != options.Model.InputSize)
            throw new InvalidDataException(
                $"Initial model shape is input={model.InputSize}, hidden={model.HiddenSize}; requested input={options.Model.InputSize}, hidden={options.Model.HiddenSize}.");
        Console.WriteLine($"Loaded initial weights: {path}");
        return model;
    }
}


