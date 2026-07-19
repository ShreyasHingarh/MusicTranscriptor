namespace ModelTrainer.Midi;

public sealed record MidiNoteEvent(int MidiNote, double StartSeconds, double DurationSeconds, int Velocity);

public static class MidiFileReader
{
    public static IReadOnlyList<MidiNoteEvent> ReadNotes(string path)
    {
        var reader = new MidiReader(File.ReadAllBytes(path));
        if (reader.ReadAscii(4) != "MThd")
            throw new InvalidDataException("MIDI header missing.");

        var headerLength = reader.ReadInt32BigEndian();
        reader.ReadUInt16BigEndian();
        var trackCount = reader.ReadUInt16BigEndian();
        var ticksPerQuarter = reader.ReadUInt16BigEndian();
        if ((ticksPerQuarter & 0x8000) != 0)
            throw new NotSupportedException("SMPTE MIDI timing is not supported.");
        reader.Skip(headerLength - 6);

        var messages = new List<NoteMessage>();
        var tempos = new List<TempoChange> { new(0, 500000, -1) };
        var sequence = 0;
        for (var track = 0; track < trackCount; track++)
        {
            if (reader.ReadAscii(4) != "MTrk")
                throw new InvalidDataException($"MIDI track {track} header missing.");
            var trackLength = reader.ReadInt32BigEndian();
            var trackEnd = checked(reader.Position + trackLength);
            ReadTrack(reader, trackEnd, messages, tempos, ref sequence);
            reader.Position = trackEnd;
        }

        var tempoMap = tempos.OrderBy(x => x.Tick).ThenBy(x => x.Sequence)
            .GroupBy(x => x.Tick).Select(group => group.Last()).ToArray();
        var active = new Dictionary<(int Channel, int Note), Stack<NoteMessage>>();
        var notes = new List<MidiNoteEvent>();

        foreach (var message in messages.OrderBy(x => x.Tick).ThenBy(x => x.Sequence))
        {
            var key = (message.Channel, message.Note);
            if (message.IsOn)
            {
                if (!active.TryGetValue(key, out var stack))
                    active[key] = stack = new Stack<NoteMessage>();
                stack.Push(message);
            }
            else if (active.TryGetValue(key, out var stack) && stack.Count > 0)
            {
                var start = stack.Pop();
                var startSeconds = ToSeconds(start.Tick, tempoMap, ticksPerQuarter);
                var endSeconds = ToSeconds(message.Tick, tempoMap, ticksPerQuarter);
                notes.Add(new MidiNoteEvent(message.Note, startSeconds, Math.Max(0.001, endSeconds - startSeconds), start.Velocity));
            }
        }

        return notes.OrderBy(x => x.StartSeconds).ThenBy(x => x.MidiNote).ToArray();
    }

    private static void ReadTrack(MidiReader reader, int trackEnd, List<NoteMessage> messages, List<TempoChange> tempos, ref int sequence)
    {
        long tick = 0;
        byte runningStatus = 0;
        while (reader.Position < trackEnd && !reader.End)
        {
            tick += reader.ReadVariableLength();
            var status = reader.ReadByte();
            if (status < 0x80)
            {
                if (runningStatus == 0)
                    throw new InvalidDataException("Running status appeared before a channel status byte.");
                reader.Position--;
                status = runningStatus;
            }
            else if (status < 0xF0)
            {
                runningStatus = status;
            }

            if (status == 0xFF)
            {
                var type = reader.ReadByte();
                var length = reader.ReadVariableLength();
                if (type == 0x51 && length == 3)
                    tempos.Add(new TempoChange(tick, (reader.ReadByte() << 16) | (reader.ReadByte() << 8) | reader.ReadByte(), sequence++));
                else
                    reader.Skip(checked((int)length));
                continue;
            }
            if (status == 0xF0 || status == 0xF7)
            {
                reader.Skip(checked((int)reader.ReadVariableLength()));
                continue;
            }

            var command = status & 0xF0;
            var channel = status & 0x0F;
            var note = reader.ReadByte();
            var value = command == 0xC0 || command == 0xD0 ? (byte)0 : reader.ReadByte();
            if (command == 0x90 && value > 0)
                messages.Add(new NoteMessage(tick, sequence++, true, channel, note, value));
            else if (command == 0x80 || command == 0x90 && value == 0)
                messages.Add(new NoteMessage(tick, sequence++, false, channel, note, value));
        }
    }

    private static double ToSeconds(long target, IReadOnlyList<TempoChange> map, int ticksPerQuarter)
    {
        long previous = 0;
        var tempo = 500000;
        var seconds = 0.0;
        foreach (var change in map)
        {
            if (change.Tick > target)
                break;
            seconds += (change.Tick - previous) * tempo / 1000000.0 / ticksPerQuarter;
            previous = change.Tick;
            tempo = change.MicrosecondsPerQuarter;
        }
        return seconds + (target - previous) * tempo / 1000000.0 / ticksPerQuarter;
    }

    private sealed record NoteMessage(long Tick, int Sequence, bool IsOn, int Channel, int Note, int Velocity);
    private sealed record TempoChange(long Tick, int MicrosecondsPerQuarter, int Sequence);

    private sealed class MidiReader
    {
        private readonly byte[] _bytes;
        public int Position { get; set; }
        public bool End => Position >= _bytes.Length;
        public MidiReader(byte[] bytes) => _bytes = bytes;
        public byte ReadByte() => _bytes[Position++];
        public void Skip(int count) => Position += Math.Max(0, count);
        public string ReadAscii(int count) { var value = System.Text.Encoding.ASCII.GetString(_bytes, Position, count); Position += count; return value; }
        public int ReadInt32BigEndian() => (ReadByte() << 24) | (ReadByte() << 16) | (ReadByte() << 8) | ReadByte();
        public ushort ReadUInt16BigEndian() => (ushort)((ReadByte() << 8) | ReadByte());
        public long ReadVariableLength()
        {
            long value = 0;
            byte current;
            do { current = ReadByte(); value = (value << 7) | (uint)(current & 0x7F); } while ((current & 0x80) != 0);
            return value;
        }
    }
}
