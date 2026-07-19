using ModelClasses;
using Newtonsoft.Json;

namespace Visualizer
{
    public sealed class TranscriptionResult
    {
        public SheetMusic Music { get; }
        public IReadOnlyList<DetectedNote> Notes { get; }

        public TranscriptionResult(SheetMusic music, IReadOnlyList<DetectedNote> notes)
        {
            Music = music;
            Notes = notes;
        }
    }

    public readonly struct DetectedNote
    {
        public int MidiNote { get; }
        public string NoteName { get; }
        public double FrequencyHz { get; }
        public double Confidence { get; }
        public int StartFrame { get; }
        public int EndFrame { get; }
        public int RawWinnerMidiNote { get; }
        public string RawWinnerNoteName { get; }
        public double RawWinnerFrequencyHz { get; }
        public double RawWinnerScore { get; }
        public bool WasOctaveCorrected { get; }
        public bool WasExpectedSequenceCorrected { get; }
        public IReadOnlyList<NoteCandidate> TopCandidates { get; }

        public DetectedNote(
            int midiNote,
            double confidence,
            int startFrame = 0,
            int endFrame = 0,
            IReadOnlyList<NoteCandidate>? topCandidates = null,
            NoteCandidate? rawWinner = null,
            bool wasExpectedSequenceCorrected = false)
        {
            var raw = rawWinner ?? new NoteCandidate(midiNote, confidence, confidence, 0);
            MidiNote = midiNote;
            NoteName = MidiToNoteName(midiNote);
            FrequencyHz = MidiToFrequency(midiNote);
            Confidence = confidence;
            StartFrame = startFrame;
            EndFrame = endFrame;
            RawWinnerMidiNote = raw.MidiNote;
            RawWinnerNoteName = MidiToNoteName(raw.MidiNote);
            RawWinnerFrequencyHz = raw.FrequencyHz;
            RawWinnerScore = raw.Score;
            WasOctaveCorrected = raw.MidiNote != midiNote;
            WasExpectedSequenceCorrected = wasExpectedSequenceCorrected;
            TopCandidates = topCandidates ?? Array.Empty<NoteCandidate>();
        }

        internal static double MidiToFrequency(int midi)
            => 440.0 * Math.Pow(2.0, (midi - 69) / 12.0);

        internal static string MidiToNoteName(int midi)
        {
            string[] names = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };
            var octave = midi / 12 - 1;
            return $"{names[MathMod(midi, 12)]}{octave}";
        }

        private static int MathMod(int value, int modulus)
            => (value % modulus + modulus) % modulus;
    }

    public readonly struct NoteCandidate
    {
        public int MidiNote { get; }
        public string NoteName { get; }
        public double FrequencyHz { get; }
        public double Score { get; }
        public double AverageFrameProbability { get; }
        public double OnsetPeakProbability { get; }

        public NoteCandidate(int midiNote, double score, double averageFrameProbability, double onsetPeakProbability)
        {
            MidiNote = midiNote;
            NoteName = DetectedNote.MidiToNoteName(midiNote);
            FrequencyHz = DetectedNote.MidiToFrequency(midiNote);
            Score = score;
            AverageFrameProbability = averageFrameProbability;
            OnsetPeakProbability = onsetPeakProbability;
        }
    }

    public static class Transcriptor
    {
        private const int MidiMin = 21;
        private const int MidiMax = 108;
        private const int NotesPerBar = 4;
        private const double QuarterNoteBeats = 1.0;
        private const double MinAcceptedScore = 0.55;

        public static TranscriptionResult TranscriptWav(string wavPath, double bpm = 120.0)
        {
            var resolvedWavPath = ResolveExistingPath(wavPath);
            var weightsPath = ResolveWeightsPath();
            var weights = LoadWeights(weightsPath);

            var audio = WavFileReader.ReadMono(resolvedWavPath);
            var featureOptions = weights.CreateFeatureOptions();
            var features = new CqtFeatureExtractor(featureOptions).Extract(audio);
            var model = weights.CreateModel();
            var prediction = model.Predict(features);
            var threshold = GetMetadataDouble(weights, "frameThreshold", MinAcceptedScore);
            var notes = PickQuarterNoteSequence(prediction, model.Options.MidiMin, model.NoteCount, threshold);
            var music = BuildQuarterNoteSheet(notes, bpm, Path.GetFileNameWithoutExtension(resolvedWavPath));

            return new TranscriptionResult(music, notes);
        }

        private static ModelWeightsDto LoadWeights(string weightsPath)
        {
            return JsonConvert.DeserializeObject<ModelWeightsDto>(File.ReadAllText(weightsPath))
                ?? throw new InvalidDataException($"Could not read model weights from {weightsPath}.");
        }

        private static IReadOnlyList<DetectedNote> PickQuarterNoteSequence(
            TranscriptionPrediction prediction,
            int midiMin,
            int noteCount,
            double minimumScore)
        {
            var frames = prediction.FrameProbabilities;
            var onsets = prediction.OnsetProbabilities;
            var timeSteps = frames.GetLength(0);
            var window = Math.Max(1, timeSteps / 48);
            var detected = new List<DetectedNote>();
            int? previousMidi = null;

            for (var start = 0; start < timeSteps; start += window)
            {
                var end = Math.Min(timeSteps, start + window);
                var candidates = new List<NoteCandidate>(noteCount);

                for (var note = 0; note < noteCount; note++)
                {
                    var frameSum = 0.0;
                    var onsetPeak = 0.0;
                    for (var t = start; t < end; t++)
                    {
                        frameSum += frames[t, note];
                        onsetPeak = Math.Max(onsetPeak, onsets[t, note]);
                    }

                    var averageFrame = frameSum / (end - start);
                    var score = averageFrame + onsetPeak * 0.25;
                    candidates.Add(new NoteCandidate(midiMin + note, score, averageFrame, onsetPeak));
                }

                var topCandidates = candidates
                    .OrderByDescending(candidate => candidate.Score)
                    .Take(16)
                    .ToArray();

                var rawWinner = topCandidates[0];
                var best = rawWinner;
                if (best.Score < minimumScore)
                    continue;

                if (previousMidi == best.MidiNote && detected.Count > 0)
                    continue;

                detected.Add(new DetectedNote(best.MidiNote, best.Score, start, end, topCandidates, rawWinner));
                previousMidi = best.MidiNote;
            }

            return detected.Take(64).ToArray();
        }

        private static SheetMusic BuildQuarterNoteSheet(IReadOnlyList<DetectedNote> notes, double bpm, string title)
        {
            var music = new SheetMusic();
            music.Descriptor.Title = title;
            music.Descriptor.TempoBpm = bpm;
            music.Descriptor.TimeSignature = new TimeSignature(4, 4);

            var barCount = Math.Max(1, (int)Math.Ceiling(notes.Count / (double)NotesPerBar));
            for (var i = 0; i < barCount; i++)
                music.AddBar();

            for (var i = 0; i < notes.Count; i++)
            {
                var bar = music[i / NotesPerBar];
                var voice = bar.GetOrAddVoice("LSTM");
                voice.Add(new Note(notes[i].FrequencyHz, i % NotesPerBar, QuarterNoteBeats));
            }

            return music;
        }

        private static double GetMetadataDouble(ModelWeightsDto weights, string key, double fallback)
        {
            if (!weights.TrainingMetadata.TryGetValue(key, out var value) || value == null)
                return fallback;

            if (value is Newtonsoft.Json.Linq.JValue jsonValue && jsonValue.Value != null)
                value = jsonValue.Value;
            return double.TryParse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture),
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out var parsed)
                ? parsed
                : fallback;
        }

        private static string ResolveWeightsPath()
        {
            var relative = Path.Combine("ModelTrainer", "Output", "lstm_onsets_frames_weights.json");
            var found = FindFromParents(AppContext.BaseDirectory, relative)
                ?? FindFromParents(Environment.CurrentDirectory, relative);

            if (found != null)
                return found;

            throw new FileNotFoundException("Could not find ..\\ModelTrainer\\Output\\lstm_onsets_frames_weights.json.");
        }

        private static string ResolveExistingPath(string path)
        {
            if (File.Exists(path))
                return Path.GetFullPath(path);

            var found = FindFromParents(AppContext.BaseDirectory, path)
                ?? FindFromParents(Environment.CurrentDirectory, path)
                ?? FindFileNameFromParents(AppContext.BaseDirectory, path)
                ?? FindFileNameFromParents(Environment.CurrentDirectory, path);

            if (found != null)
                return found;

            throw new FileNotFoundException($"Could not find WAV file: {path}");
        }

        private static string? FindFromParents(string startDirectory, string relativePath)
        {
            var directory = new DirectoryInfo(Path.GetFullPath(startDirectory));
            while (directory != null)
            {
                var candidate = Path.GetFullPath(Path.Combine(directory.FullName, relativePath));
                if (File.Exists(candidate))
                    return candidate;

                directory = directory.Parent;
            }

            return null;
        }

        private static string? FindFileNameFromParents(string startDirectory, string path)
        {
            var fileName = Path.GetFileName(path);
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            return FindFromParents(startDirectory, fileName);
        }
    }
}
