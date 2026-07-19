using System.Numerics;

namespace ModelClasses;

public sealed class CqtFeatureExtractor
{
    private readonly FeatureOptions _options;
    private readonly double[] _window;

    public CqtFeatureExtractor(FeatureOptions options)
    {
        if (options.WindowSize < 256 || (options.WindowSize & (options.WindowSize - 1)) != 0)
            throw new ArgumentOutOfRangeException(nameof(options.WindowSize), "The analysis window must be a power of two and at least 256 samples.");
        if (options.HopSize <= 0 || options.AnalysisSampleRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(options), "Hop size and analysis sample rate must be positive.");

        _options = options;
        _window = Enumerable.Range(0, options.WindowSize)
            .Select(i => 0.5 - 0.5 * Math.Cos(2.0 * Math.PI * i / (options.WindowSize - 1)))
            .ToArray();
    }

    public double HopSeconds => _options.HopSize / (double)_options.AnalysisSampleRate;

    public double[,] Extract(AudioBuffer audio)
    {
        if (audio.Samples.Length == 0)
            throw new InvalidDataException("Audio file contains no samples.");

        var samples = Resample(audio.Samples, audio.SampleRate, _options.AnalysisSampleRate);
        var frameCount = 1 + (samples.Length - 1) / _options.HopSize;
        var noteCount = _options.MidiMax - _options.MidiMin + 1;
        var raw = new double[frameCount, noteCount];
        var fftBuffer = new Complex[_options.WindowSize];
        var halfWindow = _options.WindowSize / 2;

        // Each frame is centered on its label time. Zero padding keeps the first
        // and final MIDI events aligned instead of shifting labels by half a window.
        for (var frame = 0; frame < frameCount; frame++)
        {
            var center = frame * _options.HopSize;
            var start = center - halfWindow;
            var frameMean = 0.0;
            var validSamples = 0;
            for (var i = 0; i < _options.WindowSize; i++)
            {
                var sourceIndex = start + i;
                if (sourceIndex < 0 || sourceIndex >= samples.Length)
                    continue;
                frameMean += samples[sourceIndex];
                validSamples++;
            }
            frameMean /= Math.Max(1, validSamples);

            for (var i = 0; i < _options.WindowSize; i++)
            {
                var sourceIndex = start + i;
                var sample = sourceIndex >= 0 && sourceIndex < samples.Length
                    ? samples[sourceIndex] - frameMean
                    : 0.0;
                fftBuffer[i] = new Complex(sample * _window[i], 0.0);
            }

            FastFourierTransform.Forward(fftBuffer);

            for (var note = 0; note < noteCount; note++)
            {
                var midi = _options.MidiMin + note;
                var energy = LogFrequencyBandEnergy(fftBuffer, MidiToFrequency(midi), _options.AnalysisSampleRate);
                raw[frame, note] = Math.Log(1.0 + energy);
            }
        }

        var harmonic = HarmonicPercussiveSeparator.KeepHarmonicContent(raw);
        var salience = BuildFundamentalSalience(harmonic);
        NormalizeInPlace(salience);
        return _options.IncludeDeltaFeatures ? AppendDelta(salience) : salience;
    }

    private static double[,] BuildFundamentalSalience(double[,] bands)
    {
        var timeSteps = bands.GetLength(0);
        var noteCount = bands.GetLength(1);
        var result = new double[timeSteps, noteCount];
        var upperOffsets = new[] { 12, 19, 24, 28, 31, 36 };
        var upperWeights = new[] { 0.42, 0.26, 0.18, 0.12, 0.08, 0.05 };
        var lowerOffsets = new[] { 12, 19, 24 };
        var lowerWeights = new[] { 0.55, 0.25, 0.15 };

        for (var time = 0; time < timeSteps; time++)
        {
            for (var note = 0; note < noteCount; note++)
            {
                var fundamental = bands[time, note];
                var score = fundamental;
                for (var index = 0; index < upperOffsets.Length; index++)
                {
                    var upper = note + upperOffsets[index];
                    if (upper < noteCount)
                        score += upperWeights[index] * bands[time, upper];
                }
                for (var index = 0; index < lowerOffsets.Length; index++)
                {
                    var lower = note - lowerOffsets[index];
                    if (lower >= 0)
                        score -= lowerWeights[index] * bands[time, lower];
                }

                result[time, note] = score;
            }
        }
        return result;
    }

    private static double LogFrequencyBandEnergy(Complex[] spectrum, double frequency, int sampleRate)
    {
        var exactBin = frequency * spectrum.Length / sampleRate;
        if (exactBin <= 0.0 || exactBin >= spectrum.Length / 2.0)
            return 0.0;

        var halfSemitoneRatio = Math.Pow(2.0, 1.0 / 24.0);
        var semitoneHalfWidth = exactBin * (halfSemitoneRatio - 1.0 / halfSemitoneRatio);
        var radius = Math.Max(1.25, semitoneHalfWidth);
        var first = Math.Max(1, (int)Math.Floor(exactBin - radius * 1.75));
        var last = Math.Min(spectrum.Length / 2 - 1, (int)Math.Ceiling(exactBin + radius * 1.75));
        var weightedEnergy = 0.0;
        var weightSum = 0.0;

        for (var bin = first; bin <= last; bin++)
        {
            var distance = (bin - exactBin) / radius;
            var weight = Math.Exp(-0.5 * distance * distance);
            var magnitude = spectrum[bin].Magnitude;
            weightedEnergy += weight * magnitude * magnitude;
            weightSum += weight;
        }

        return weightSum <= 0.0 ? 0.0 : Math.Sqrt(weightedEnergy / weightSum);
    }

    private static double[] Resample(double[] samples, int sourceRate, int targetRate)
    {
        if (sourceRate <= 0)
            throw new InvalidDataException("Audio sample rate must be positive.");
        if (sourceRate == targetRate)
            return samples;

        var targetLength = Math.Max(1, (int)Math.Round(samples.Length * targetRate / (double)sourceRate));
        var result = new double[targetLength];
        var ratio = sourceRate / (double)targetRate;

        for (var i = 0; i < targetLength; i++)
        {
            var sourcePosition = i * ratio;
            if (ratio <= 1.0)
            {
                var left = Math.Min(samples.Length - 1, (int)sourcePosition);
                var right = Math.Min(samples.Length - 1, left + 1);
                var fraction = sourcePosition - left;
                result[i] = samples[left] * (1.0 - fraction) + samples[right] * fraction;
                continue;
            }

            var first = Math.Max(0, (int)Math.Floor(sourcePosition - ratio / 2.0));
            var last = Math.Min(samples.Length - 1, (int)Math.Ceiling(sourcePosition + ratio / 2.0));
            var sum = 0.0;
            for (var source = first; source <= last; source++)
                sum += samples[source];
            result[i] = sum / Math.Max(1, last - first + 1);
        }

        return result;
    }

    private static double[,] AppendDelta(double[,] values)
    {
        var timeSteps = values.GetLength(0);
        var bins = values.GetLength(1);
        var result = new double[timeSteps, bins * 2];
        for (var t = 0; t < timeSteps; t++)
        {
            for (var b = 0; b < bins; b++)
            {
                var current = values[t, b];
                var previous = t == 0 ? current : values[t - 1, b];
                result[t, b] = current;
                result[t, bins + b] = Math.Max(0.0, current - previous);
            }
        }
        return result;
    }

    private static double MidiToFrequency(int midi)
        => 440.0 * Math.Pow(2.0, (midi - 69) / 12.0);

    private static void NormalizeInPlace(double[,] values)
    {
        var timeSteps = values.GetLength(0);
        var bins = values.GetLength(1);
        for (var time = 0; time < timeSteps; time++)
        {
            var mean = 0.0;
            for (var bin = 0; bin < bins; bin++)
                mean += values[time, bin];
            mean /= Math.Max(1, bins);

            var variance = 0.0;
            for (var bin = 0; bin < bins; bin++)
            {
                var difference = values[time, bin] - mean;
                variance += difference * difference;
            }

            var standardDeviation = Math.Sqrt(variance / Math.Max(1, bins)) + 1e-6;
            for (var bin = 0; bin < bins; bin++)
                values[time, bin] = Math.Clamp((values[time, bin] - mean) / standardDeviation, -4.0, 4.0);
        }
    }
}

internal static class FastFourierTransform
{
    public static void Forward(Complex[] buffer)
    {
        var n = buffer.Length;
        for (var i = 1; i < n; i++)
        {
            var bit = n >> 1;
            var j = i;
            while ((j & bit) != 0)
            {
                j ^= bit;
                bit >>= 1;
            }
            j ^= bit;
            if (i < j)
                (buffer[i], buffer[j]) = (buffer[j], buffer[i]);
        }

        for (var length = 2; length <= n; length <<= 1)
        {
            var angle = -2.0 * Math.PI / length;
            var rotation = new Complex(Math.Cos(angle), Math.Sin(angle));
            for (var i = 0; i < n; i += length)
            {
                var phase = Complex.One;
                for (var j = 0; j < length / 2; j++)
                {
                    var even = buffer[i + j];
                    var odd = buffer[i + j + length / 2] * phase;
                    buffer[i + j] = even + odd;
                    buffer[i + j + length / 2] = even - odd;
                    phase *= rotation;
                }
            }
        }
    }
}
