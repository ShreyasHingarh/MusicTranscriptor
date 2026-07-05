using Newtonsoft.Json;

using MathNet.Numerics;
using MathNet.Numerics.IntegralTransforms;

using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Xna.Framework;


namespace Visualizer
{
    public static class Transcriptor
    {
        /// <summary>
        /// data: spectrogram frames. Each frame is magnitudes for bins 0..N-1.
        /// Produces a loose monophonic transcription for testing your SheetMusic display.
        /// </summary>
        static Dictionary<int, double> FindHarmonicBins(double[] frame, int sampleRate, int fftSize, int maxHarmonics = 10)
        {
            // Step 1: Log magnitude → complex
            var logSpectrum = Array.ConvertAll(frame, m => new Complex32((float)Math.Log(m + 1e-10), 0));

            // Step 2: Inverse FFT = cepstrum
            Fourier.Inverse(logSpectrum, FourierOptions.NoScaling);

            double[] cepstrum = Array.ConvertAll(logSpectrum, x => (double)x.Real);

            // Step 3: Find peak quefrency within human pitch range (50Hz - 1000Hz)
            int minQuefrency = sampleRate / 1000;
            int maxQuefrency = Math.Min(sampleRate / 50, cepstrum.Length / 2);

            int peakIndex = minQuefrency;
            double peakValue = double.MinValue;
            for (int i = minQuefrency; i <= maxQuefrency; i++)
            {
                if (cepstrum[i] > peakValue)
                {
                    peakValue = cepstrum[i];
                    peakIndex = i;
                }
            }

            // Step 4: Convert quefrency peak → F0 → fundamental bin
            double f0 = (double)sampleRate / peakIndex;
            double hzPerBin = (double)sampleRate / fftSize;
            int fundamentalBin = (int)Math.Round(f0 / hzPerBin);

            // Step 5: Return bin → magnitude dictionary for each harmonic
            var harmonicBins = new Dictionary<int, double>();
            for (int h = 1; h <= maxHarmonics; h++)
            {
                int bin = fundamentalBin * h;
                if (bin >= frame.Length) break;
                harmonicBins[bin] = frame[bin];  // magnitude straight from the original frame
            }

            return harmonicBins;
        }
        public static double[][] Transcript(in List<double[]> data, out SheetMusic music,
            double sampleRate = 44100,
            int fftSize = 4096,
            int hopSize = 512,
            double bpm = 120
        )
        {
            music = new SheetMusic();
            music.Descriptor.TempoBpm = bpm;
            music.Descriptor.TimeSignature = new TimeSignature(4, 4);

            if (data == null || data.Count == 0) return new double[0][];

            // If your frame length is N/2+1, infer FFT size = (N-1)*2
            int inferredFftSize = (data[0].Length - 1) * 2;
            fftSize = inferredFftSize;

            // timing: frame index -> beats
            double secondsPerFrame = hopSize / sampleRate;
            double beatsPerFrame = secondsPerFrame * (bpm / 60.0);

            List<Dictionary<int, double>> bestBins = new List<Dictionary<int, double>>();
            double[][] frequencies = new double[data.Count][];

            for (int f = 0; f < data.Count; f++)
            {
                var frame = data[f];

                frequencies[f] = ConvertBinsToFrequencies(FindHarmonicBins(frame, (int)sampleRate, fftSize,1), sampleRate, fftSize);

            }
            return frequencies;
        }

        private static double[] ConvertBinsToFrequencies(Dictionary<int,double> BinsToMagnitude, double sampleRate, int fftSize)
        {
            var freq = new double[BinsToMagnitude.Count];

            var i = 0;
            foreach(var item in BinsToMagnitude.Keys)
            {
                freq[i] = BinToHz(item, sampleRate, fftSize);
                i++;
            }
            return freq;
        }
        private static double BinToHz(double bin, double sampleRate, int fftSize)
            => (bin * sampleRate) / fftSize;

        private static double Quantize(double x, double grid)
            => Math.Round(x / grid) * grid;

        

        private static double Percentile(double[] values, double p)
        {
            if (values == null || values.Length == 0) return 0;
            p = Math.Clamp(p, 0.0, 1.0);

            Array.Sort(values); 
            double idx = p * (values.Length - 1);
            int lo = (int)Math.Floor(idx);
            int hi = (int)Math.Ceiling(idx);

            if (lo == hi) return values[lo];
            double t = idx - lo;
            return values[lo] * (1 - t) + values[hi] * t;
        }        
    }
}