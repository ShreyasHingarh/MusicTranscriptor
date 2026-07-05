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
        private GraphicsDevice graphicsDevice;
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

        private Dictionary<int, int> conversion = new Dictionary<int, int>
        {
            {1000,  4},
            {5000,  2},
            {10000, 1},
            {25000,  1}
        };
                                              
        public STFT(Data data, GraphicsDevice device, int maxLength, int startPosX)
        {
            try
            {
                audioStream = TitleContainer.OpenStream(data.FilePath);
            }
            catch
            {
                hasBeenSetUp = false;
                return;
            }   
            graphicsDevice = device;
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

        //The DynamicSound_BufferNeeded function is responsible for performing the STFT
        private void DynamicSound_BufferNeeded(object sender, EventArgs e)
        {
            if (!IsAudioPlaying()) return;
            int bytesRead = reader.Read(buffer, 0, bufferSize);
            if (bytesRead > 0)
            {
                // Submit the buffer for playback
                dynamicSound.SubmitBuffer(buffer);

                // Existing visualization code...
                Complex[] complexed = new Complex[bufferSize];
                for (int i = 0; i < bufferSize; i++)
                {
                    complexed[i] = new Complex(windowingFunction[i] * buffer[i], 0);
                }
                Fourier.Forward(complexed, FourierOptions.NoScaling);
                //complexed = FFT(complexed);
                double[] MagnitudeSpectrum = new double[bufferSize / 2 + 1];
                for (int i = 0; i < MagnitudeSpectrum.Length; i++)
                {
                    MagnitudeSpectrum[i] = complexed[i].Magnitude;
                }
                magnitudeQueue.Enqueue(MagnitudeSpectrum);

                // Move to next buffer position
                if (audioStream.Position - bufferSize + hopsize < audioStream.Length && audioStream.Position < audioStream.Length)
                {
                    audioStream.Position = audioStream.Position - bufferSize + hopsize;
                }
            }
            else
            {
                File.WriteAllText("C:\\Users\\shrey\\OneDrive\\Documents\\Projects\\GitHub\\Github\\Passion\\NotationLevelAMT\\Visualizer\\temp.json", JsonConvert.SerializeObject(fullData));
                dynamicSound.Stop();
            }
        }
        
        //private Complex[] FFT(Complex[] input)
        //{
        //    int n = input.Length;
        //    if (n <= 1) return input;
        //    if ((n & (n - 1)) != 0) throw new Exception("u actual goofy");

        //    Complex[] even = new Complex[n / 2];
        //    for(int i = 0;i < n/2;i++)
        //    {
        //        even[i] = input[i*2];
        //    }
        //    Complex[] newEven = FFT(even);

        //    Complex[] odd = new Complex[n / 2];
        //    for (int i = 0; i < n / 2; i++)
        //    {
        //        odd[i] = input[i * 2 + 1];
        //    }
        //    Complex[] newOdd = FFT(odd);
            
        //    Complex[] result = new Complex[n];
        //    for (int i = 0;i < n/2;i++)
        //    {
        //        Complex thing = Complex.Exp(-2 * Math.PI * Complex.ImaginaryOne * i / n) * newOdd[i];
        //        result[i] = newEven[i] + thing;
        //        result[i + n / 2] = newEven[i] - thing;
        //    }
        //    return result;
        //}
        public void RunAudio()
        {
            dynamicSound.Play();         
        }
        public void PauseAudio()
        {
            dynamicSound.Pause();
        }
        public void Restart()
        {
            dynamicSound.Stop();
            // Reset stream to the start of audio data
            audioStream.Position = 0;
            reader.BaseStream.Position = 0;
            reader.ReadBytes(22); // Skip WAV header
            AudioChannels channel = (AudioChannels)reader.ReadInt16();
            sampleRate = reader.ReadInt32();
            // Optionally clear visualization state
            magnitudeQueue.Clear();
            fullData = new List<double[]>();
            spectrogramTexture.SetData(clearData);
            currentColumnIndex = 0;
        }
        public void UpdateVisualization()
        {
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
            processOneColumn(newMagnitudeData, bin, DisplayBound, min, columnMax);
            currentColumnIndex++;
            if (currentColumnIndex >= spectrogramWidth)
            {
                currentColumnIndex = 0;
            }
        }
        private void processOneColumn(double[] magnitudeData, int binBound, int DisplayBound,double min, double max)
        {
            int sizePerBin = conversion[DisplayBound];
            int y = spectrogramHeight - 1;
            for (int frequencyBin = 0; frequencyBin < binBound + 1; frequencyBin++)
            {
                double avg = magnitudeData[frequencyBin];
                double normalizedValue = Normalize(min, max, avg);

                Color color;
                if (normalizedValue > 0.1)
                {
                    color = ChooseColor(normalizedValue);
                }
                else
                {
                    color = Color.Black;
                }
                for (int i = 0; i < sizePerBin; i++)
                {
                    if (y >= 0)
                    {
                        columnColorData[y] = color;
                        y--; // Move up
                    }
                }
                if (y < 0) break;
            }

            //fill in remaining 
            while (y >= 0)
            {
                columnColorData[y] = Color.Black;
                y--;
            }

            spectrogramTexture.SetData(0, new Rectangle(currentColumnIndex, 0, 1, spectrogramHeight), columnColorData, 0, spectrogramHeight);
        }
        private Color ChooseColor(double normalizedValue)
        {
            // *** Use your original power curve (or similar) ***
            // This is CRITICAL for high-contrast images.
            // It makes quiet sounds dark and loud sounds bright.
            // Your original '2.5' is a good start.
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
