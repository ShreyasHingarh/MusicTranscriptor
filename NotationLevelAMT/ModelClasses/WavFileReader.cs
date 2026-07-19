namespace ModelClasses;

public sealed class AudioBuffer
{
    public double[] Samples { get; }
    public int SampleRate { get; }

    public AudioBuffer(double[] samples, int sampleRate)
    {
        Samples = samples;
        SampleRate = sampleRate;
    }
}

public static class WavFileReader
{
    public static AudioBuffer ReadMono(string path)
    {
        using var stream = File.OpenRead(path);
        using var reader = new BinaryReader(stream);

        if (new string(reader.ReadChars(4)) != "RIFF")
            throw new InvalidDataException("Not a RIFF WAV file.");

        reader.ReadInt32();
        if (new string(reader.ReadChars(4)) != "WAVE")
            throw new InvalidDataException("Not a WAVE file.");

        ushort audioFormat = 0;
        ushort channels = 0;
        int sampleRate = 0;
        ushort bitsPerSample = 0;
        byte[]? data = null;

        while (reader.BaseStream.Position + 8 <= reader.BaseStream.Length)
        {
            var chunkId = new string(reader.ReadChars(4));
            var chunkSize = reader.ReadInt32();
            var chunkStart = reader.BaseStream.Position;

            if (chunkId == "fmt ")
            {
                audioFormat = reader.ReadUInt16();
                channels = reader.ReadUInt16();
                sampleRate = reader.ReadInt32();
                reader.ReadInt32();
                reader.ReadUInt16();
                bitsPerSample = reader.ReadUInt16();
            }
            else if (chunkId == "data")
            {
                data = reader.ReadBytes(chunkSize);
            }

            reader.BaseStream.Position = chunkStart + chunkSize + (chunkSize % 2);
        }

        if (data == null || sampleRate <= 0 || channels == 0)
            throw new InvalidDataException("WAV file is missing fmt or data chunk.");

        var bytesPerSample = bitsPerSample / 8;
        if (bytesPerSample <= 0)
            throw new NotSupportedException($"Unsupported WAV bit depth: {bitsPerSample}");

        var frameCount = data.Length / (bytesPerSample * channels);
        var samples = new double[frameCount];

        for (var frame = 0; frame < frameCount; frame++)
        {
            double sum = 0;
            for (var ch = 0; ch < channels; ch++)
            {
                var offset = (frame * channels + ch) * bytesPerSample;
                sum += ReadSample(data, offset, audioFormat, bitsPerSample);
            }
            samples[frame] = sum / channels;
        }

        return new AudioBuffer(samples, sampleRate);
    }

    private static double ReadSample(byte[] data, int offset, ushort audioFormat, ushort bitsPerSample)
    {
        if (audioFormat == 3 && bitsPerSample == 32)
            return BitConverter.ToSingle(data, offset);

        if (audioFormat != 1)
            throw new NotSupportedException($"Unsupported WAV format {audioFormat}. Only PCM and float32 are supported.");

        return bitsPerSample switch
        {
            8 => (data[offset] - 128) / 128.0,
            16 => BitConverter.ToInt16(data, offset) / 32768.0,
            24 => ReadInt24(data, offset) / 8388608.0,
            32 => BitConverter.ToInt32(data, offset) / 2147483648.0,
            _ => throw new NotSupportedException($"Unsupported PCM bit depth {bitsPerSample}.")
        };
    }

    private static int ReadInt24(byte[] data, int offset)
    {
        var value = data[offset] | (data[offset + 1] << 8) | (data[offset + 2] << 16);
        if ((value & 0x800000) != 0)
            value |= unchecked((int)0xFF000000);
        return value;
    }
}
