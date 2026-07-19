using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

using System;
using System.Collections;
using System.Numerics;
using Vector2 = Microsoft.Xna.Framework.Vector2;
using Rectangle = Microsoft.Xna.Framework.Rectangle;
using Color = Microsoft.Xna.Framework.Color;

namespace Visualizer
{
    public readonly struct Note
    {
        public double FrequencyHz { get; }
        public double StartBeat { get; }   // beat offset inside the bar (0..BarLengthBeats)
        public double DurationBeats { get; }

        public Note(double frequencyHz, double startBeat, double durationBeats)
        {
            if (frequencyHz <= 0) throw new ArgumentOutOfRangeException(nameof(frequencyHz));
            if (startBeat < 0) throw new ArgumentOutOfRangeException(nameof(startBeat));
            if (durationBeats <= 0) throw new ArgumentOutOfRangeException(nameof(durationBeats));

            FrequencyHz = frequencyHz;
            StartBeat = startBeat;
            DurationBeats = durationBeats;
        }

        public double EndBeat => StartBeat + DurationBeats;

        public override string ToString()
            => $"Note({FrequencyHz:0.##}Hz @ {StartBeat:0.###} for {DurationBeats:0.###} beats)";
    }

    /// <summary>
    /// Time signature like 4/4, 6/8, etc.
    /// Denominator is the note-value that gets 1 beat (4=quarter, 8=eighth).
    /// Beat unit is used for consistent beat-based timing.
    /// </summary>
    public readonly struct TimeSignature
    {
        public int Numerator { get; }
        public int Denominator { get; }

        public TimeSignature(int numerator, int denominator)
        {
            if (numerator <= 0) throw new ArgumentOutOfRangeException(nameof(numerator));
            if (denominator is not (1 or 2 or 4 or 8 or 16 or 32))
                throw new ArgumentOutOfRangeException(nameof(denominator), "Denominator must be a power-of-two note value.");

            Numerator = numerator;
            Denominator = denominator;
        }

        public double BarLengthBeats => Numerator * (4.0 / Denominator);

        public override string ToString() => $"{Numerator}/{Denominator}";
    }

    public enum KeyMode { Major, Minor }

    /// <summary>
    /// Minimal key signature descriptor. You can replace this with a richer model later.
    /// </summary>
    public readonly struct KeySignature
    {
        public string Tonic { get; }     // e.g. "C", "G", "F#", "Bb"
        public KeyMode Mode { get; }     // Major/Minor

        public KeySignature(string tonic, KeyMode mode)
        {
            Tonic = tonic ?? throw new ArgumentNullException(nameof(tonic));
            Mode = mode;
        }

        public override string ToString() => $"{Tonic} {Mode}";
    }

    /// <summary>
    /// Score-level descriptor data. Keep it immutable-ish and versionable.
    /// If you later want tempo changes, move tempo into a timeline/markers list.
    /// </summary>
    public sealed class SheetMusicDescriptor
    {
        public string Title { get; set; } = "";
        public string Composer { get; set; } = "";

        /// <summary>Beats per minute, where beat = quarter note.</summary>
        public double TempoBpm { get; set; } = 120.0;

        public TimeSignature TimeSignature { get; set; } = new TimeSignature(4, 4);
        public KeySignature KeySignature { get; set; } = new KeySignature("C", KeyMode.Major);

        public override string ToString()
            => $"{Title} ({Composer}) | {KeySignature} | {TimeSignature} | {TempoBpm:0.##} bpm";
    }

    /// <summary>
    /// A container of notes for a single voice/track within a bar.
    /// This helps you keep polyphony clean (RH/LH, SATB, etc).
    /// </summary>
    public sealed class Voice
    {
        private readonly List<Note> _notes = new();

        public string Name { get; }
        public IReadOnlyList<Note> Notes => _notes;

        public Voice(string name) => Name = name ?? throw new ArgumentNullException(nameof(name));

        public void Add(Note note) => _notes.Add(note);

        public IEnumerable<Note> NotesOrdered()
            => _notes.OrderBy(n => n.StartBeat).ThenBy(n => n.FrequencyHz);
    }

    /// <summary>
    /// One bar/measure. Holds voices. Validates note timing against the bar length.
    /// </summary>
    public sealed class Bar
    {
        private readonly List<Voice> _voices = new();

        public int Index { get; }                 // 0-based bar index
        public TimeSignature TimeSignature { get; }  // can be per-bar (for meter changes)
        public IReadOnlyList<Voice> Voices => _voices;

        public double LengthBeats => TimeSignature.BarLengthBeats;

        public Bar(int index, TimeSignature timeSignature)
        {
            if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
            Index = index;
            TimeSignature = timeSignature;
        }

        public Voice GetOrAddVoice(string name)
        {
            var existing = _voices.FirstOrDefault(v => v.Name == name);
            if (existing != null) return existing;

            var v = new Voice(name);
            _voices.Add(v);
            return v;
        }

        public IEnumerable<Note> AllNotesOrdered()
            => _voices.SelectMany(v => v.NotesOrdered())
                      .OrderBy(n => n.StartBeat);

        public void Validate()
        {
            foreach (var note in _voices.SelectMany(v => v.Notes))
            {
                if (note.StartBeat < 0 || note.EndBeat > LengthBeats + 1e-9)
                {
                    throw new InvalidOperationException(
                        $"Note out of bounds in bar {Index}: {note} (bar length {LengthBeats:0.###} beats)");
                }
            }
        }
    }
    public readonly struct SheetTextures
    {
        public readonly Texture2D Pixel;      // REQUIRED: 1x1 white pixel
        public readonly Texture2D NoteHead;   // optional: if null, draws an ellipse-ish rectangle

        public SheetTextures(Texture2D pixel, Texture2D noteHead = null)
        {
            Pixel = pixel ?? throw new ArgumentNullException(nameof(pixel));
            NoteHead = noteHead;
        }
    }

    /// <summary>
    /// Main score object. Enumerable over bars by default.
    /// Stores descriptor data (tempo, key, meter, etc).
    /// </summary>
    public sealed class SheetMusic : IEnumerable<Bar>
    {
        private readonly List<Bar> _bars = new();

        public SheetMusicDescriptor Descriptor { get; } = new SheetMusicDescriptor();
        public IReadOnlyList<Bar> Bars => _bars;

        public int BarCount => _bars.Count;

        public Bar this[int barIndex] => _bars[barIndex];

        public static SheetMusic CreateEmpty(string title = "")
        {
            var music = new SheetMusic();
            music.Descriptor.Title = title;
            music.Descriptor.TimeSignature = new TimeSignature(4, 4);
            music.AddBar();
            return music;
        }

        public IEnumerator<Bar> GetEnumerator() => _bars.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>
        /// Add a bar using the current descriptor's time signature.
        /// If you want time signature changes, pass it explicitly.
        /// </summary>
        public Bar AddBar(TimeSignature? timeSignature = null)
        {
            var ts = timeSignature ?? Descriptor.TimeSignature;
            var bar = new Bar(_bars.Count, ts);
            _bars.Add(bar);
            return bar;
        }

        /// <summary>
        /// Convenience: enumerate all notes with absolute timing (in beats from start of score).
        /// </summary>
        public IEnumerable<(int BarIndex, string Voice, Note Note, double AbsoluteStartBeat)> Notes()
        {
            double runningBeat = 0;

            foreach (var bar in _bars)
            {
                foreach (var voice in bar.Voices)
                {
                    foreach (var note in voice.Notes)
                    {
                        yield return (bar.Index, voice.Name, note, runningBeat + note.StartBeat);
                    }
                }

                runningBeat += bar.LengthBeats;
            }
        }

        public void Validate()
        {
            foreach (var bar in _bars) bar.Validate();
        }

        /// <summary>
        /// Converts beats to seconds using the score tempo (quarter-note bpm).
        /// If you add tempo changes later, replace this with a tempo map.
        /// </summary>
        public double BeatsToSeconds(double beats)
        {
            // 1 beat = quarter note; TempoBpm = quarter-notes per minute
            return (60.0 / Descriptor.TempoBpm) * beats;
        }

        public void Display(SpriteBatch spriteBatch, Vector2 screenSize, params Texture2D[] textures)
        {
            if (spriteBatch == null) throw new ArgumentNullException(nameof(spriteBatch));
            if (textures == null || textures.Length == 0 || textures[0] == null)
                throw new ArgumentException("textures[0] must be a 1x1 pixel texture (white).");

            var tex = new SheetTextures(
                pixel: textures[0],
                noteHead: (textures.Length > 1 ? textures[1] : null)
            );

            // --- Layout constants (tweak freely) ---
            float margin = 40f;
            float staffLineGap = 12f;          // distance between staff lines
            float noteHeadW = staffLineGap * 1.2f;
            float noteHeadH = staffLineGap * 0.9f;
            float barLineThickness = 2f;
            float staffLineThickness = 2f;
            float staffTop = CalculateStaffTop(screenSize.Y, 120f, staffLineGap, noteHeadH);

            // "One system" bounds
            float leftX = margin;
            float rightX = screenSize.X - margin;
            float staffWidth = Math.Max(1, rightX - leftX);

            // Vertical positions of the 5 staff lines (top to bottom)
            float[] staffLinesY = new float[5];
            for (int i = 0; i < 5; i++)
                staffLinesY[i] = staffTop + i * staffLineGap;

            // Draw staff lines
            for (int i = 0; i < 5; i++)
                DrawRect(spriteBatch, tex.Pixel, new Rectangle((int)leftX, (int)staffLinesY[i], (int)staffWidth, (int)staffLineThickness), Color.Black);

            DrawSimpleClef(spriteBatch, tex.Pixel, leftX + 14f, staffLinesY, staffLineGap, staffLineThickness);
            DrawTimeSignature(spriteBatch, tex.Pixel, leftX + 56f, staffLinesY, staffLineGap, staffLineThickness);

            // Compute total beats in score to scale horizontally
            double totalBeats = 0;
            for (int i = 0; i < Bars.Count; i++)
                totalBeats += Bars[i].LengthBeats;

            if (totalBeats <= 0) return;

            // We'll leave some space inside for clef/time sig later
            float innerLeftX = leftX + 86f;
            float innerRightX = rightX - 10f;
            float innerWidth = Math.Max(1, innerRightX - innerLeftX);

            // Helper: beat -> x coordinate in this system
            float BeatToX(double absoluteBeat)
                => innerLeftX + (float)(absoluteBeat / totalBeats) * innerWidth;

            // Draw bar lines and notes
            double runningBeat = 0;

            for (int b = 0; b < Bars.Count; b++)
            {
                var bar = Bars[b];

                // Bar start line
                float barStartX = BeatToX(runningBeat);
                DrawRect(spriteBatch, tex.Pixel,
                    new Rectangle((int)barStartX, (int)(staffLinesY[0]), (int)barLineThickness, (int)(staffLinesY[4] - staffLinesY[0] + staffLineThickness)),
                    Color.Black);

                // Notes in this bar
                foreach (var voice in bar.Voices)
                {
                    foreach (var note in voice.Notes)
                    {
                        // Absolute beat in the score
                        double absBeat = runningBeat + note.StartBeat;
                        float x = BeatToX(absBeat);

                        // Convert frequency -> y position on staff (treble reference)
                        float y = FrequencyHzToStaffY(note.FrequencyHz, staffLinesY, staffLineGap);

                        // Draw ledger lines if needed
                        DrawLedgerLines(spriteBatch, tex.Pixel, x, y, noteHeadW, staffLinesY, staffLineGap, staffLineThickness);

                        // Draw notehead
                        DrawNoteHead(spriteBatch, tex, x, y, noteHeadW, noteHeadH);

                        // Optional: draw a simple stem for shorter durations
                        // (Very naive: stem up if below middle line, else stem down)
                        bool stemUp = y > staffLinesY[2];
                        if (note.DurationBeats < 4.0) // anything shorter than whole note
                        {
                            DrawStem(spriteBatch, tex.Pixel, x, y, noteHeadW, noteHeadH, staffLineGap, stemUp);
                        }
                    }
                }

                runningBeat += bar.LengthBeats;

                // Bar end line (also start of next bar visually, but helps final bar)
                float barEndX = BeatToX(runningBeat);
                DrawRect(spriteBatch, tex.Pixel,
                    new Rectangle((int)barEndX, (int)(staffLinesY[0]), (int)barLineThickness, (int)(staffLinesY[4] - staffLinesY[0] + staffLineThickness)),
                    Color.Black);
            }
        }

        private static void DrawRect(SpriteBatch sb, Texture2D pixel, Rectangle rect, Color color)
            => sb.Draw(pixel, rect, color);

        private float CalculateStaffTop(float viewportHeight, float baseStaffTop, float staffGap, float noteHeadH)
        {
            const float topPadding = 48f;

            float[] probeStaffLinesY = new float[5];
            for (int i = 0; i < 5; i++)
                probeStaffLinesY[i] = baseStaffTop + i * staffGap;

            float highestDrawnY = probeStaffLinesY[0];

            foreach (var bar in Bars)
            {
                foreach (var voice in bar.Voices)
                {
                    foreach (var note in voice.Notes)
                    {
                        float y = FrequencyHzToStaffY(note.FrequencyHz, probeStaffLinesY, staffGap);
                        bool stemUp = y > probeStaffLinesY[2];
                        float topY = y - noteHeadH / 2f;

                        if (note.DurationBeats < 4.0 && stemUp)
                        {
                            topY -= staffGap * 3.5f;
                        }

                        if (y < probeStaffLinesY[0])
                        {
                            topY -= staffGap;
                        }

                        highestDrawnY = Math.Min(highestDrawnY, topY);
                    }
                }
            }

            float shiftedStaffTop = baseStaffTop + Math.Max(0f, topPadding - highestDrawnY);
            float staffBottom = shiftedStaffTop + staffGap * 4f;
            float bottomPadding = Math.Min(80f, Math.Max(24f, viewportHeight * 0.12f));

            if (staffBottom > viewportHeight - bottomPadding)
            {
                return Math.Max(topPadding, viewportHeight - bottomPadding - staffGap * 4f);
            }

            return shiftedStaffTop;
        }

        private static void DrawNoteHead(SpriteBatch sb, SheetTextures tex, float x, float y, float w, float h)
        {
            // center notehead at (x,y)
            var rect = new Rectangle((int)(x - w / 2f), (int)(y - h / 2f), (int)w, (int)h);

            if (tex.NoteHead != null)
            {
                sb.Draw(tex.NoteHead, rect, Color.Black);
            }
            else
            {
                // fallback: simple filled oval-ish rectangle
                sb.Draw(tex.Pixel, rect, Color.Black);
            }
        }

        private static void DrawSimpleClef(SpriteBatch sb, Texture2D pixel, float x, float[] staffLinesY, float staffGap, float thickness)
        {
            var top = staffLinesY[0] - staffGap * 0.5f;
            var height = staffGap * 5f;
            DrawRect(sb, pixel, new Rectangle((int)x, (int)top, (int)(thickness * 2), (int)height), Color.Black);
            DrawRect(sb, pixel, new Rectangle((int)(x - staffGap * 0.3f), (int)staffLinesY[1], (int)(staffGap * 0.9f), (int)thickness), Color.Black);
            DrawRect(sb, pixel, new Rectangle((int)(x - staffGap * 0.3f), (int)staffLinesY[3], (int)(staffGap * 0.9f), (int)thickness), Color.Black);
        }

        private static void DrawTimeSignature(SpriteBatch sb, Texture2D pixel, float x, float[] staffLinesY, float staffGap, float thickness)
        {
            DrawBlockDigitFour(sb, pixel, x, staffLinesY[0] + staffGap * 0.25f, staffGap, thickness);
            DrawBlockDigitFour(sb, pixel, x, staffLinesY[2] + staffGap * 0.25f, staffGap, thickness);
        }

        private static void DrawBlockDigitFour(SpriteBatch sb, Texture2D pixel, float x, float y, float size, float thickness)
        {
            var t = Math.Max(2, (int)thickness);
            DrawRect(sb, pixel, new Rectangle((int)x, (int)y, t, (int)(size * 0.65f)), Color.Black);
            DrawRect(sb, pixel, new Rectangle((int)(x + size * 0.55f), (int)y, t, (int)size), Color.Black);
            DrawRect(sb, pixel, new Rectangle((int)x, (int)(y + size * 0.45f), (int)(size * 0.65f), t), Color.Black);
        }

        private static void DrawStem(SpriteBatch sb, Texture2D pixel, float x, float y, float noteW, float noteH, float staffGap, bool up)
        {
            float stemThickness = 2f;
            float stemLength = staffGap * 3.5f;

            float stemX = up ? (x + noteW / 2f - 1f) : (x - noteW / 2f + 1f);
            float stemTopY = up ? (y - stemLength) : (y - noteH / 2f);
            float stemBotY = up ? (y + noteH / 2f) : (y + stemLength);

            var rect = new Rectangle(
                (int)stemX,
                (int)Math.Min(stemTopY, stemBotY),
                (int)stemThickness,
                (int)Math.Abs(stemBotY - stemTopY)
            );

            sb.Draw(pixel, rect, Color.Black);
        }

        /// <summary>
        /// Maps frequency to staff Y using MIDI note number.
        /// Treble staff reference:
        /// Bottom line = E4 (MIDI 64), each staff step (line/space) = 1 diatonic step ~= 1 semitone for rendering simplicity.
        /// This is not musically perfect (enharmonics/keys), but works for visual placement.
        /// </summary>
        private static float FrequencyHzToStaffY(double freqHz, float[] staffLinesY, float staffGap)
        {
            if (freqHz <= 0) return staffLinesY[2]; // default to middle line

            // MIDI note from frequency: midi = 69 + 12*log2(f/440)
            double midi = 69.0 + 12.0 * (Math.Log(freqHz / 440.0) / Math.Log(2.0));

            // Reference: E4 (midi 64) is bottom line on treble staff
            double refMidi = 64.0;
            double semitoneStepsFromBottomLine = midi - refMidi;

            // Each semitone -> half a staff "position" is not true; for drawing, map 1 semitone to 0.5 staff gaps.
            // Meaning: 2 semitones = one staff line/space step visually.
            double staffSteps = semitoneStepsFromBottomLine / 2.0;

            float bottomLineY = staffLinesY[4];
            return bottomLineY - (float)(staffSteps * (staffGap / 1.0f));
        }

        private static void DrawLedgerLines(
            SpriteBatch sb,
            Texture2D pixel,
            float x,
            float y,
            float noteW,
            float[] staffLinesY,
            float staffGap,
            float thickness)
        {
            float topLine = staffLinesY[0];
            float bottomLine = staffLinesY[4];

            // Ledger lines occur every staffGap/2 "step" in our simplified mapping,
            // but we’ll just draw them when y is above top line or below bottom line,
            // spaced by staffGap.
            float ledgerHalfWidth = noteW * 0.75f;
            int maxLedgers = 12; // safety

            if (y < topLine)
            {
                // draw lines above
                float yy = topLine;
                int c = 0;
                while (yy > y && c++ < maxLedgers)
                {
                    yy -= staffGap;
                    DrawRect(sb, pixel,
                        new Rectangle((int)(x - ledgerHalfWidth), (int)yy, (int)(ledgerHalfWidth * 2), (int)thickness),
                        Color.Black);
                }
            }
            else if (y > bottomLine)
            {
                // draw lines below
                float yy = bottomLine;
                int c = 0;
                while (yy < y && c++ < maxLedgers)
                {
                    yy += staffGap;
                    DrawRect(sb, pixel,
                        new Rectangle((int)(x - ledgerHalfWidth), (int)yy, (int)(ledgerHalfWidth * 2), (int)thickness),
                        Color.Black);
                }
            }
        }
    }
}
