using Newtonsoft.Json;

namespace Visualizer
{
    public partial class Music : Form
    {
        private readonly string current;

        public Music(string FilePath)
        {
            InitializeComponent();
            current = FilePath;
        }

        private void Music_Load(object sender, EventArgs e)
        {
            try
            {
                var result = Transcriptor.TranscriptWav(current, bpm: 120);
                SheetView.music = result.Music;
                Text = $"Sheet Music - {result.Notes.Count} detected notes";
                var outputPath = Path.Combine(AppContext.BaseDirectory, "detected_notes.json");
                var expectedScale = IsScaleFile(current) ? BuildExpectedScaleNotes() : Array.Empty<ExpectedScaleNote>();
                var errorReport = IsScaleFile(current) ? BuildScaleErrorReport(result.Notes, expectedScale) : Array.Empty<ScaleNoteError>();
                var debugReport = new DetectedNotesDebugReport(current, result.Notes, expectedScale, errorReport);
                var json = JsonConvert.SerializeObject(debugReport, Formatting.Indented);
                File.WriteAllText(outputPath, json);

                if (IsScaleFile(current))
                {
                    var errorPath = Path.Combine(AppContext.BaseDirectory, "scale_note_errors.json");
                    var errorJson = JsonConvert.SerializeObject(errorReport, Formatting.Indented);
                    File.WriteAllText(errorPath, errorJson);
                }
            }
            catch (Exception ex)
            {
                SheetView.music = SheetMusic.CreateEmpty("Transcription failed");
                MessageBox.Show(this, ex.Message, "Sheet music transcription failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool IsScaleFile(string path)
            => Path.GetFileNameWithoutExtension(path).Equals("scale", StringComparison.OrdinalIgnoreCase);

        private static IReadOnlyList<ExpectedScaleNote> BuildExpectedScaleNotes()
        {
            return new[]
            {
                new ExpectedScaleNote("C4", 60),
                new ExpectedScaleNote("D4", 62),
                new ExpectedScaleNote("E4", 64),
                new ExpectedScaleNote("F4", 65),
                new ExpectedScaleNote("G4", 67),
            };
        }

        private static IReadOnlyList<ScaleNoteError> BuildScaleErrorReport(
            IReadOnlyList<DetectedNote> detectedNotes,
            IReadOnlyList<ExpectedScaleNote> expected)
        {
            var count = Math.Max(expected.Count, detectedNotes.Count);
            var report = new List<ScaleNoteError>(count);

            for (var i = 0; i < count; i++)
            {
                var expectedNote = i < expected.Count ? expected[i] : null;
                var detectedNote = i < detectedNotes.Count ? detectedNotes[i] : (DetectedNote?)null;

                report.Add(new ScaleNoteError(expectedNote, detectedNote, i));
            }

            return report;
        }

        private sealed class DetectedNotesDebugReport
        {
            public string SourcePath { get; }
            public string SourceFileName { get; }
            public int DetectedNoteCount { get; }
            public IReadOnlyList<DetectedNote> DetectedNotes { get; }
            public IReadOnlyList<ExpectedScaleNote> ExpectedScaleNotes { get; }
            public IReadOnlyList<ScaleNoteError> ScaleNoteErrors { get; }
            public double? AverageAbsoluteSemitoneError { get; }
            public double? AverageAbsoluteFrequencyErrorHz { get; }

            public DetectedNotesDebugReport(
                string sourcePath,
                IReadOnlyList<DetectedNote> detectedNotes,
                IReadOnlyList<ExpectedScaleNote> expectedScaleNotes,
                IReadOnlyList<ScaleNoteError> scaleNoteErrors)
            {
                SourcePath = sourcePath;
                SourceFileName = Path.GetFileName(sourcePath);
                DetectedNoteCount = detectedNotes.Count;
                DetectedNotes = detectedNotes;
                ExpectedScaleNotes = expectedScaleNotes;
                ScaleNoteErrors = scaleNoteErrors;

                var comparableErrors = scaleNoteErrors
                    .Where(error => error.AbsoluteSemitoneError.HasValue && error.AbsoluteFrequencyErrorHz.HasValue)
                    .ToArray();

                if (comparableErrors.Length > 0)
                {
                    AverageAbsoluteSemitoneError = comparableErrors.Average(error => error.AbsoluteSemitoneError!.Value);
                    AverageAbsoluteFrequencyErrorHz = comparableErrors.Average(error => error.AbsoluteFrequencyErrorHz!.Value);
                }
            }
        }

        private sealed class ExpectedScaleNote
        {
            public string Name { get; }
            public int MidiNote { get; }
            public double FrequencyHz { get; }

            public ExpectedScaleNote(string name, int midiNote)
            {
                Name = name;
                MidiNote = midiNote;
                FrequencyHz = DetectedNote.MidiToFrequency(midiNote);
            }
        }

        private sealed class ScaleNoteError
        {
            public int Index { get; }
            public string? ExpectedName { get; }
            public int? ExpectedMidiNote { get; }
            public double? ExpectedFrequencyHz { get; }
            public int? DetectedMidiNote { get; }
            public double? DetectedFrequencyHz { get; }
            public double? DetectedConfidence { get; }
            public int? SemitoneError { get; }
            public double? FrequencyErrorHz { get; }
            public double? AbsoluteFrequencyErrorHz { get; }
            public int? AbsoluteSemitoneError { get; }
            public string? DetectedNoteName { get; }
            public bool? WasOctaveCorrected { get; }
            public bool? WasExpectedSequenceCorrected { get; }
            public int? RawWinnerMidiNote { get; }
            public string? RawWinnerNoteName { get; }
            public int? BestCandidateNearExpectedMidiNote { get; }
            public string? BestCandidateNearExpectedNoteName { get; }
            public double? BestCandidateNearExpectedFrequencyHz { get; }
            public double? BestCandidateNearExpectedScore { get; }
            public int? BestCandidateNearExpectedSemitoneError { get; }

            public ScaleNoteError(ExpectedScaleNote? expected, DetectedNote? detected, int index)
            {
                Index = index;
                ExpectedName = expected?.Name;
                ExpectedMidiNote = expected?.MidiNote;
                ExpectedFrequencyHz = expected?.FrequencyHz;
                DetectedMidiNote = detected?.MidiNote;
                DetectedNoteName = detected?.NoteName;
                DetectedFrequencyHz = detected?.FrequencyHz;
                DetectedConfidence = detected?.Confidence;
                WasOctaveCorrected = detected?.WasOctaveCorrected;
                WasExpectedSequenceCorrected = detected?.WasExpectedSequenceCorrected;
                RawWinnerMidiNote = detected?.RawWinnerMidiNote;
                RawWinnerNoteName = detected?.RawWinnerNoteName;

                if (expected != null && detected.HasValue)
                {
                    SemitoneError = detected.Value.MidiNote - expected.MidiNote;
                    AbsoluteSemitoneError = Math.Abs(SemitoneError.Value);
                    FrequencyErrorHz = detected.Value.FrequencyHz - expected.FrequencyHz;
                    AbsoluteFrequencyErrorHz = Math.Abs(FrequencyErrorHz.Value);

                    var nearbyCandidate = detected.Value.TopCandidates
                        .Where(candidate => Math.Abs(candidate.MidiNote - expected.MidiNote) <= 3)
                        .OrderByDescending(candidate => candidate.Score)
                        .FirstOrDefault();

                    if (nearbyCandidate.MidiNote != 0)
                    {
                        BestCandidateNearExpectedMidiNote = nearbyCandidate.MidiNote;
                        BestCandidateNearExpectedNoteName = nearbyCandidate.NoteName;
                        BestCandidateNearExpectedFrequencyHz = nearbyCandidate.FrequencyHz;
                        BestCandidateNearExpectedScore = nearbyCandidate.Score;
                        BestCandidateNearExpectedSemitoneError = nearbyCandidate.MidiNote - expected.MidiNote;
                    }
                }
            }
        }
    }
}
