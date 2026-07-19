using ModelClasses;
using ModelTrainer.Configuration;
using ModelTrainer.Midi;

namespace ModelTrainer.Labels;

public sealed class PianoRollLabels
{
    public double[,] Frames { get; }
    public double[,] Onsets { get; }

    public PianoRollLabels(double[,] frames, double[,] onsets)
    {
        Frames = frames;
        Onsets = onsets;
    }
}

public sealed class PianoRollLabelBuilder
{
    private readonly LabelOptions _options;

    public PianoRollLabelBuilder(LabelOptions options) => _options = options;

    public PianoRollLabels Build(IReadOnlyList<MidiNoteEvent> notes, int timeSteps, double hopSeconds)
    {
        var noteCount = _options.MidiMax - _options.MidiMin + 1;
        var frames = new double[timeSteps, noteCount];
        var onsets = new double[timeSteps, noteCount];

        foreach (var note in notes)
        {
            if (note.MidiNote < _options.MidiMin || note.MidiNote > _options.MidiMax)
                continue;

            var index = note.MidiNote - _options.MidiMin;
            var startFrame = Math.Clamp((int)Math.Floor(note.StartSeconds / hopSeconds), 0, timeSteps - 1);
            var endFrame = Math.Clamp((int)Math.Ceiling((note.StartSeconds + note.DurationSeconds) / hopSeconds), startFrame + 1, timeSteps);

            for (var t = startFrame; t < endFrame; t++)
                frames[t, index] = 1.0;

            var onsetRadius = Math.Max(0, (int)Math.Round(_options.OnsetToleranceSeconds / hopSeconds));
            for (var t = Math.Max(0, startFrame - onsetRadius); t <= Math.Min(timeSteps - 1, startFrame + onsetRadius); t++)
                onsets[t, index] = 1.0;
        }

        return new PianoRollLabels(frames, onsets);
    }
}


