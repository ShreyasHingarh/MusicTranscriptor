using System.Security.Cryptography;
using System.Text;
using ModelClasses;
using ModelTrainer.Configuration;
using ModelTrainer.Labels;
using ModelTrainer.Midi;

namespace ModelTrainer.Dataset;

public sealed class TrainingExampleBuilder
{
    private readonly CqtFeatureExtractor _featureExtractor;
    private readonly PianoRollLabelBuilder _labelBuilder;
    private readonly FeatureOptions _featureOptions;
    private readonly LabelOptions _labelOptions;
    private readonly string _cacheRoot;

    public TrainingExampleBuilder(
        CqtFeatureExtractor featureExtractor,
        PianoRollLabelBuilder labelBuilder,
        FeatureOptions featureOptions,
        LabelOptions labelOptions)
    {
        _featureExtractor = featureExtractor;
        _labelBuilder = labelBuilder;
        _featureOptions = featureOptions;
        _labelOptions = labelOptions;
        _cacheRoot = Path.Combine(Environment.CurrentDirectory, "Cache");
    }

    public IReadOnlyList<TrainingExample> Build(IReadOnlyList<WavMidiPair> pairs)
    {
        var examples = new List<TrainingExample>(pairs.Count);
        for (var index = 0; index < pairs.Count; index++)
        {
            var pair = pairs[index];
            try
            {
                if (TryLoadCached(pair, out var cached))
                {
                    examples.Add(cached);
                    ReportProgress(index, pairs.Count, examples.Count);
                    continue;
                }

                var audio = WavFileReader.ReadMono(pair.WavPath);
                var notes = MidiFileReader.ReadNotes(pair.MidiPath);
                var features = _featureExtractor.Extract(audio);
                var labels = _labelBuilder.Build(notes, features.GetLength(0), _featureExtractor.HopSeconds);
                if (examples.Count == 0)
                {
                    var firstNote = notes.FirstOrDefault();
                    Console.WriteLine(
                        $"First example: {pair.Name}, audio={audio.Samples.Length / (double)audio.SampleRate:0.000}s, " +
                        $"notes={notes.Count}, firstMidi={firstNote?.MidiNote}, firstStart={firstNote?.StartSeconds:0.000}, " +
                        $"firstDur={firstNote?.DurationSeconds:0.000}, frames={features.GetLength(0)}, " +
                        $"frameLabels={CountPositive(labels.Frames)}, onsetLabels={CountPositive(labels.Onsets)}, " +
                        $"featureSep={FeatureSeparation(features, labels.Frames):0.000}");
                }

                var example = new TrainingExample(pair.Name, pair.Category, features, labels.Frames, labels.Onsets, _featureExtractor.HopSeconds);
                examples.Add(example);
                SaveCached(pair, example);
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Skipping {pair.Name}: {exception.Message}");
            }

            ReportProgress(index, pairs.Count, examples.Count);
        }
        return examples;
    }

    private void ReportProgress(int index, int total, int built)
    {
        if ((index + 1) % 50 == 0 || index + 1 == total)
            Console.WriteLine($"Built {built} examples from {index + 1}/{total} pairs...");
    }

    private bool TryLoadCached(WavMidiPair pair, out TrainingExample example)
    {
        example = null!;
        var path = CachePath(pair);
        if (!File.Exists(path))
            return false;

        try
        {
            using var reader = new BinaryReader(File.OpenRead(path));
            if (reader.ReadString() != "NLAMT-CACHE-6")
                return false;
            var timeSteps = reader.ReadInt32();
            var featureCount = reader.ReadInt32();
            var noteCount = reader.ReadInt32();
            var hopSeconds = reader.ReadDouble();
            example = new TrainingExample(
                pair.Name,
                pair.Category,
                ReadMatrix(reader, timeSteps, featureCount),
                ReadMatrix(reader, timeSteps, noteCount),
                ReadMatrix(reader, timeSteps, noteCount),
                hopSeconds);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }

    private void SaveCached(WavMidiPair pair, TrainingExample example)
    {
        Directory.CreateDirectory(_cacheRoot);
        using var writer = new BinaryWriter(File.Create(CachePath(pair)));
        writer.Write("NLAMT-CACHE-6");
        writer.Write(example.TimeSteps);
        writer.Write(example.FeatureCount);
        writer.Write(example.NoteCount);
        writer.Write(example.HopSeconds);
        WriteMatrix(writer, example.Features);
        WriteMatrix(writer, example.FrameLabels);
        WriteMatrix(writer, example.OnsetLabels);
    }

    private string CachePath(WavMidiPair pair)
    {
        var wav = new FileInfo(pair.WavPath);
        var midi = new FileInfo(pair.MidiPath);
        var identity = string.Join('|', "feature-v6",
            Path.GetFullPath(pair.WavPath), wav.Length, wav.LastWriteTimeUtc.Ticks,
            Path.GetFullPath(pair.MidiPath), midi.Length, midi.LastWriteTimeUtc.Ticks,
            _featureOptions.AnalysisSampleRate, _featureOptions.WindowSize, _featureOptions.HopSize,
            _featureOptions.MidiMin, _featureOptions.MidiMax, _featureOptions.IncludeDeltaFeatures,
            _labelOptions.MidiMin, _labelOptions.MidiMax, _labelOptions.OnsetToleranceSeconds);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity)));
        return Path.Combine(_cacheRoot, hash + ".bin");
    }

    private static double[,] ReadMatrix(BinaryReader reader, int rows, int columns)
    {
        var result = new double[rows, columns];
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
                result[row, column] = reader.ReadDouble();
        }
        return result;
    }

    private static void WriteMatrix(BinaryWriter writer, double[,] values)
    {
        for (var row = 0; row < values.GetLength(0); row++)
        {
            for (var column = 0; column < values.GetLength(1); column++)
                writer.Write(values[row, column]);
        }
    }

    private static double FeatureSeparation(double[,] features, double[,] labels)
    {
        var positive = 0.0;
        var negative = 0.0;
        var positiveCount = 0;
        var negativeCount = 0;
        for (var time = 0; time < labels.GetLength(0); time++)
        {
            for (var note = 0; note < labels.GetLength(1); note++)
            {
                if (labels[time, note] > 0.5) { positive += features[time, note]; positiveCount++; }
                else { negative += features[time, note]; negativeCount++; }
            }
        }
        return positive / Math.Max(1, positiveCount) - negative / Math.Max(1, negativeCount);
    }

    private static int CountPositive(double[,] values)
    {
        var count = 0;
        foreach (var value in values)
        {
            if (value > 0.5) count++;
        }
        return count;
    }
}
