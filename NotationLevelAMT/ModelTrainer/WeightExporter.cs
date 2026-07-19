using ModelClasses;
using ModelTrainer.Configuration;
using ModelTrainer.Training;
using Newtonsoft.Json;

namespace ModelTrainer.Export;

public static class WeightExporter
{
    public static void Save(LstmOnsetsFramesModel model, TrainingOptions options, TrainingReport report, string outputPath)
    {
        var dto = ModelWeightsDto.FromModel(model, options.Features);
        dto.TrainingMetadata = new Dictionary<string, object>
        {
            ["createdUtc"] = DateTime.UtcNow.ToString("O"),
            ["epochs"] = report.Epochs,
            ["elapsedSeconds"] = report.Elapsed.TotalSeconds,
            ["validationFrameLoss"] = report.Validation.FrameLoss,
            ["validationOnsetLoss"] = report.Validation.OnsetLoss,
            ["validationFrameF1"] = report.Validation.FrameF1,
            ["validationOnsetF1"] = report.Validation.OnsetF1,
            ["validationPitchFrequencyMaeHz"] = report.Validation.OnsetPitchFrequencyMaeHz,
            ["validationPitchSemitoneMae"] = report.Validation.OnsetPitchSemitoneMae,
            ["testFrameLoss"] = report.Test.FrameLoss,
            ["testOnsetLoss"] = report.Test.OnsetLoss,
            ["testFrameF1"] = report.Test.FrameF1,
            ["testOnsetF1"] = report.Test.OnsetF1,
            ["testPitchFrequencyMaeHz"] = report.Test.OnsetPitchFrequencyMaeHz,
            ["testPitchSemitoneMae"] = report.Test.OnsetPitchSemitoneMae,
            ["testExactPitchAccuracy"] = report.Test.ExactPitchAccuracy,
            ["testWithinOneSemitoneAccuracy"] = report.Test.WithinOneSemitoneAccuracy,
            ["frameThreshold"] = report.Validation.FrameThreshold,
            ["onsetThreshold"] = report.Validation.OnsetThreshold,
            ["analysisSampleRate"] = options.Features.AnalysisSampleRate,
            ["windowSize"] = options.Features.WindowSize,
            ["hopSize"] = options.Features.HopSize,
            ["inputSize"] = options.Model.InputSize,
            ["hiddenSize"] = options.Model.HiddenSize,
            ["learningRate"] = options.Training.LearningRate,
            ["framePositiveWeight"] = options.Training.FramePositiveWeight,
            ["onsetPositiveWeight"] = options.Training.OnsetPositiveWeight,
            ["negativeSequencesPerPositive"] = options.Training.NegativeSequencesPerPositive,
            ["chordExampleMultiplier"] = options.Training.ChordExampleMultiplier,
            ["featureLayout"] = "[88 normalized fundamental-salience MIDI bands][88 positive deltas]",
            ["architecture"] = "learned spectral templates, pitch-shared LSTM, direct template skips, separate onset/frame heads"
        };

        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllText(outputPath, JsonConvert.SerializeObject(dto, Formatting.Indented));
    }
}


