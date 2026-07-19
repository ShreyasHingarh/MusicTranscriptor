using MathNet.Numerics;
using MathNet.Numerics.IntegralTransforms;

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

using System.Collections.Concurrent;
using System.Drawing;
using System.Text.Json.Serialization;

using Newtonsoft.Json;

using Color = Microsoft.Xna.Framework.Color;
using Complex = System.Numerics.Complex;
using Rectangle = Microsoft.Xna.Framework.Rectangle;
using Vector2 = Microsoft.Xna.Framework.Vector2;
namespace Visualizer
{

    public class STFT
    {        
        public bool hasBeenSetUp = false;

        public List<double[]> fullData = new List<double[]>();
        private ConcurrentQueue<double[]> magnitudeQueue = new ConcurrentQueue<double[]>();
        public double Multiplier;
        public int maxFrequencyBin = 0;
        
        private DynamicSoundEffectInstance dynamicSound;
        private Stream audioStream; 
        private BinaryReader reader;
        private byte[] buffer;
        private int bufferSize; //other words: frame size i hope lol
        private int hopsize;
        private double[] windowingFunction;
        private int sampleRate;
        private Color[] clearData;

        public Data currentData;
        public Texture2D spectrogramTexture;
        private Color[] columnColorData;
        private double currentMax = 1.0;
        private int spectrogramHeight = 425;
        private int spectrogramWidth;
        private int currentColumnIndex = 0;
        private bool reachedEndOfAudio = false;

        public STFT(Data data, GraphicsDevice device, int maxLength, int startPosX)
        {
            try
            {
                audioStream = OpenAudioStream(data.FilePath);
            }
            catch
            {
                hasBeenSetUp = false;
                return;
            }   
            currentData = data.CreateCopy();
            hasBeenSetUp = true;
            Multiplier = data.Multiplier;
            //grid = new Grid(device, max: maxLength, start: startPosX);
            spectrogramWidth = maxLength;
            spectrogramTexture = new Texture2D(device, spectrogramWidth, spectrogramHeight);
            columnColorData = new Color[spectrogramHeight];

            reader = new BinaryReader(audioStream);

            bufferSize = data.windowSize;
            hopsize = bufferSize - data.overlapSize;
            buffer = new byte[bufferSize];

            windowingFunction = new double[bufferSize];
            for (int i = 0; i < bufferSize; i++)
            {
                windowingFunction[i] = data.Function(i, bufferSize);
            }

            clearData = new Color[spectrogramWidth * spectrogramHeight];

            for (int i = 0; i < spectrogramWidth * spectrogramHeight; i++)
            {
                clearData[i] = Color.Black;
            }

            reader.ReadBytes(22);
            AudioChannels channel = (AudioChannels)reader.ReadInt16();
            sampleRate = reader.ReadInt32();
            dynamicSound = new DynamicSoundEffectInstance(sampleRate, channel);
            dynamicSound.BufferNeeded += DynamicSound_BufferNeeded;
            PauseAudio();
        }

        public static double HannWindow(int i, int bufferSize) => 0.5 * (1 - Math.Cos(2 * Math.PI * i / (bufferSize - 1)));
        public static double HammWindow(int i, int bufferSize) => 0.54 - 0.46 * Math.Cos(2 * Math.PI * i / (bufferSize - 1));

        private static Stream OpenAudioStream(string filePath)
        {
            if (File.Exists(filePath))
                return File.OpenRead(Path.GetFullPath(filePath));

            var baseDirectoryPath = Path.Combine(AppContext.BaseDirectory, filePath);
            if (File.Exists(baseDirectoryPath))
                return File.OpenRead(baseDirectoryPath);

            var currentDirectoryPath = Path.Combine(Environment.CurrentDirectory, filePath);
            if (File.Exists(currentDirectoryPath))
                return File.OpenRead(currentDirectoryPath);

            var fileName = Path.GetFileName(filePath);
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                var baseDirectoryFileName = Path.Combine(AppContext.BaseDirectory, fileName);
                if (File.Exists(baseDirectoryFileName))
                    return File.OpenRead(baseDirectoryFileName);

                var currentDirectoryFileName = Path.Combine(Environment.CurrentDirectory, fileName);
                if (File.Exists(currentDirectoryFileName))
                    return File.OpenRead(currentDirectoryFileName);
            }

            return TitleContainer.OpenStream(filePath);
        }

        //The DynamicSound_BufferNeeded function is responsible for performing the STFT
        private void DynamicSound_BufferNeeded(object sender, EventArgs e)
        {
            QueueNextAudioBuffer();
        }

        private bool QueueNextAudioBuffer()
        {
            if (reachedEndOfAudio)
                return false;

            int bytesRead = reader.Read(buffer, 0, bufferSize);
            if (bytesRead <= 0)
            {
                reachedEndOfAudio = true;
                dynamicSound.Stop();
                return false;
            }

            dynamicSound.SubmitBuffer(buffer, 0, bytesRead);
            EnqueueSpectrum(bytesRead);
            return true;
        }

        private void EnqueueSpectrum(int bytesRead)
        {
            Complex[] complexed = new Complex[bufferSize];
            for (int i = 0; i < bufferSize; i++)
            {
                double sample = i < bytesRead ? buffer[i] : 0;
                complexed[i] = new Complex(windowingFunction[i] * sample, 0);
            }

            Fourier.Forward(complexed, FourierOptions.NoScaling);
            double[] MagnitudeSpectrum = new double[bufferSize / 2 + 1];
            for (int i = 0; i < MagnitudeSpectrum.Length; i++)
            {
                MagnitudeSpectrum[i] = complexed[i].Magnitude;
            }
            magnitudeQueue.Enqueue(MagnitudeSpectrum);
        }

        public void RunAudio()
        {
            if (reachedEndOfAudio || dynamicSound.State == SoundState.Stopped)
            {
                ResetAudioPosition();
            }

            bool queuedBuffer = false;
            while (dynamicSound.PendingBufferCount < 3 && QueueNextAudioBuffer())
            {
                queuedBuffer = true;
            }

            if (queuedBuffer || dynamicSound.PendingBufferCount > 0)
            {
                dynamicSound.Play();
            }
        }
        public void PauseAudio()
        {
            if (dynamicSound.State == SoundState.Playing)
            {
                dynamicSound.Pause();
            }
        }
        public void Restart()
        {
            dynamicSound.Stop();
            ResetAudioPosition();
        }

        private void ResetAudioPosition()
        {
            audioStream.Position = 0;
            reader.BaseStream.Position = 0;
            reader.ReadBytes(22); // Skip WAV header
            AudioChannels channel = (AudioChannels)reader.ReadInt16();
            sampleRate = reader.ReadInt32();
            reachedEndOfAudio = false;
            magnitudeQueue.Clear();
        }
        public void UpdateVisualization()
        {
            if(IsAudioPaused() || reachedEndOfAudio)
                return;
            if (magnitudeQueue.TryDequeue(out double[] spectrum))
            {
                double[] logSpectrum = new double[spectrum.Length];
                for (int i = 0; i < spectrum.Length; i++)
                {
                    logSpectrum[i] = Math.Log10(spectrum[i] + 1);
                }

                ProcessSpectrogram(logSpectrum);
            }
        }
        public bool IsAudioPlaying()
        {
            return dynamicSound.State == SoundState.Playing;
        }
        public bool IsAudioPaused()
        {
            return dynamicSound.State == SoundState.Paused;
        }
        private double Normalize(double min, double max, double value)
        {
            return ((value - min) / (max - min));
        }
     
        public void ProcessSpectrogram(double[] newMagnitudeData)
        {
            int DisplayBound = (int)currentData.frequencySize * 1000; 
            int bin = DisplayBound * bufferSize / sampleRate;
            double min = 0.0;
            double columnMax = 0.001; 
            for (int i = 0; i < bin; i++) 
            {
                if (newMagnitudeData[i] > columnMax)
                    columnMax = newMagnitudeData[i];
            }

            if (columnMax > currentMax)
            {
                currentMax = columnMax;
            }
            else
            {
                currentMax = currentMax * 0.95;
            }
            fullData.Add(newMagnitudeData);
            processOneColumn(newMagnitudeData, bin, min, columnMax);
            currentColumnIndex++;
            if (currentColumnIndex >= spectrogramWidth)
            {
                currentColumnIndex = 0;
            }
        }
        private void processOneColumn(double[] magnitudeData, int binBound, double min, double max)
        {
            Array.Fill(columnColorData, Color.Black);

            if (currentData.Scale)
            {
                FillLogarithmicColumn(magnitudeData, binBound, min, max);
            }
            else
            {
                FillLinearColumn(magnitudeData, binBound, min, max);
            }

            spectrogramTexture.SetData(0, new Rectangle(currentColumnIndex, 0, 1, spectrogramHeight), columnColorData, 0, spectrogramHeight);
        }

        private void FillLinearColumn(double[] magnitudeData, int binBound, double min, double max)
        {
            for (int y = 0; y < spectrogramHeight; y++)
            {
                double t = 1.0 - (y / (double)(spectrogramHeight - 1));
                int frequencyBin = (int)Math.Round(t * binBound);
                columnColorData[y] = BinColor(magnitudeData, frequencyBin, min, max);
            }
        }

        private void FillLogarithmicColumn(double[] magnitudeData, int binBound, double min, double max)
        {
            const double minFrequencyHz = 20.0;
            double maxFrequencyHz = Math.Max(minFrequencyHz + 1.0, binBound * sampleRate / (double)bufferSize);
            double logMin = Math.Log(minFrequencyHz);
            double logMax = Math.Log(maxFrequencyHz);

            for (int y = 0; y < spectrogramHeight; y++)
            {
                double t = 1.0 - (y / (double)(spectrogramHeight - 1));
                double frequencyHz = Math.Exp(logMin + t * (logMax - logMin));
                int frequencyBin = (int)Math.Round(frequencyHz * bufferSize / sampleRate);
                columnColorData[y] = BinColor(magnitudeData, frequencyBin, min, max);
            }
        }

        private Color BinColor(double[] magnitudeData, int frequencyBin, double min, double max)
        {
            frequencyBin = Math.Clamp(frequencyBin, 0, magnitudeData.Length - 1);
            double normalizedValue = Normalize(min, max, magnitudeData[frequencyBin]);
            return normalizedValue > 0.1 ? ChooseColor(normalizedValue) : Color.Black;
        }
        private Color ChooseColor(double normalizedValue)
        {
            float t = (float)(Math.Pow(normalizedValue, 3.5));
            t = Math.Clamp(t, 0f, 1f);

            // Define key colors from the example image:
            // Dark purple -> Red -> Yellow

            int r, g, b;

            if (t < 0.7f) // Transition from dark purple to red
            {
                // Interpolate between a dark purple (30, 0, 60) and a deep red (200, 0, 0)
                float localT = t / 0.5f; // Normalize t to range [0, 1] for this segment
                r = (int)(30 + localT * (200 - 30));
                g = 0;
                b = (int)(60 + localT * (0 - 60));
            }
            else // Transition from red to yellow
            {
                // Interpolate between a deep red (200, 0, 0) and bright yellow (255, 255, 0)
                float localT = (t - 0.5f) / 0.5f; // Normalize t to range [0, 1] for this segment
                r = (int)(200 + localT * (255 - 200));
                g = (int)(0 + localT * (255 - 0));
                b = 0;
            }

            // Ensure color components are within valid range [0, 255]
            r = Math.Clamp(r, 0, 255);
            g = Math.Clamp(g, 0, 255);
            b = Math.Clamp(b, 0, 255);

            return new Color(r, g, b);
        }

        public void DrawSpectrogram(SpriteBatch spritebatch,SpriteFont font)
        {
            //spritebatch.DrawString(font, "Time", TimePos, Color.White);
            //spritebatch.DrawString(font, "Frequency", FrequencyPos, Color.White,-(float)Math.PI/2, Microsoft.Xna.Framework.Vector2.Zero, 1, SpriteEffects.None, 0);
            spritebatch.Draw(
                spectrogramTexture,
                new Vector2(50, 25), 
                new Rectangle(currentColumnIndex, 0, spectrogramWidth - currentColumnIndex, spectrogramHeight),
                Color.White
            );
            spritebatch.Draw(
                spectrogramTexture,
                new Vector2(50 + spectrogramWidth - currentColumnIndex, 25),
                new Rectangle(0, 0, currentColumnIndex, spectrogramHeight),
                Color.White
            );
        }
    }
}
