using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

using SharpDX.MediaFoundation;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

using Color = Microsoft.Xna.Framework.Color;
using Complex = System.Numerics.Complex;
using Vector2 = Microsoft.Xna.Framework.Vector2;
namespace Visualizer
{

    internal class STFT
    {        
        public bool hasBeenSetUp = false;

        private Vector2 TimePos;
        private List<double[]> savedMagnitudeArrays { get; set; }
        private Vector2 FrequencyPos;
        private double Pow;
        private double Offset;
        private double Multiplier;
        private int Bound;
        private int DisplayBound;
        private int maxFrequencyBin = 0;
        private DynamicSoundEffectInstance dynamicSound;
        private Stream audioStream;
        private BinaryReader reader;
        private byte[] buffer;
        private int bufferSize; //other words: frame size i hope lol
        private int hopsize;
        private double[] windowingFunction;
        private int sampleRate;

        Texture2D texture;
        Grid grid;
        

        public STFT(string filePath, int windowSize, GraphicsDevice device, int overlapSize, Func<int, int, double> WindowFunction
                , double p, double off, double mult, int bound, int displayBound)
        {
            try
            {
                audioStream = TitleContainer.OpenStream(filePath);
            }
            catch
            {
                hasBeenSetUp = false;
                return;
            }
            hasBeenSetUp = true;
            Pow = p;
            Offset = off;
            Multiplier = mult;
            Bound = bound;
            DisplayBound = displayBound;
            savedMagnitudeArrays = new List<double[]>();
            grid = new Grid(device, 1); 
            
            reader = new BinaryReader(audioStream);

            bufferSize = windowSize;
            hopsize = bufferSize - overlapSize;
            buffer = new byte[bufferSize];

            windowingFunction = new double[bufferSize];
            for (int i = 0; i < bufferSize; i++)
            {
                windowingFunction[i] = WindowFunction(i,bufferSize);
            }
            
            reader.ReadBytes(22);
            AudioChannels channel = (AudioChannels)reader.ReadInt16();
            sampleRate =  reader.ReadInt32();
            dynamicSound = new DynamicSoundEffectInstance(sampleRate, channel);
            dynamicSound.BufferNeeded += DynamicSound_BufferNeeded;
            
            texture = new Texture2D(device, 1, 1);
            
        }
        public static double HannWindow(int i, int bufferSize) => 0.5 * (1 - Math.Cos(2 * Math.PI * i / (bufferSize - 1)));
        public static double HammWindow(int i, int bufferSize) => 0.54 - 0.46 * Math.Cos(2 * Math.PI * i / (bufferSize - 1));

        //The DynamicSound_BufferNeeded function is responsible for performing the STFT
        private void DynamicSound_BufferNeeded(object sender, EventArgs e)
        {
            if (savedMagnitudeArrays.Count > 0)
            {
                dynamicSound.Stop();
                return;
            }
            int bytesRead = reader.Read(buffer, 0, bufferSize);
            while (bytesRead > 0)
            {
                //apply window function to the buffer
                //and save as a complex version of windowsegment
                Complex[] complexed = new Complex[bufferSize];
                for (int i = 0; i < bufferSize; i++)
                {
                    complexed[i] = new Complex(windowingFunction[i] * buffer[i], 0);
                }
                ;
                //Perform FFT
                complexed = FFT(complexed);
                ;
                //calculate frequency spectrum, save it 
                double[] MagnitudeSpectrum = new double[bufferSize / 2 + 1];
                for (int i = 0; i < MagnitudeSpectrum.Length; i++)
                {
                    MagnitudeSpectrum[i] = complexed[i].Magnitude;
                }
                savedMagnitudeArrays.Add(MagnitudeSpectrum);

                //shift audiostream position
                if (audioStream.Position - bufferSize + hopsize < audioStream.Length && audioStream.Position < audioStream.Length)
                {
                    audioStream.Position = audioStream.Position - bufferSize + hopsize;
                }
                else break;
                bytesRead = reader.Read(buffer, 0, bufferSize);
            }
        }
        private Complex[] FFT(Complex[] input)
        {
            int n = input.Length;
            if (n <= 1) return input;
            if ((n & (n - 1)) != 0) throw new Exception("u actual goofy");

            Complex[] even = new Complex[n / 2];
            for(int i = 0;i < n/2;i++)
            {
                even[i] = input[i*2];
            }
            Complex[] newEven = FFT(even);

            Complex[] odd = new Complex[n / 2];
            for (int i = 0; i < n / 2; i++)
            {
                odd[i] = input[i * 2 + 1];
            }
            Complex[] newOdd = FFT(odd);
            
            Complex[] result = new Complex[n];
            for (int i = 0;i < n/2;i++)
            {
                Complex thing = Complex.Exp(-2 * Math.PI * Complex.ImaginaryOne * i / n) * newOdd[i];
                result[i] = newEven[i] + thing;
                result[i + n / 2] = newEven[i] - thing;
            }
            return result;
        }
        public void RunAudio()
        {
            dynamicSound.Play();            
        }
        public bool IsAudioPlaying()
        {
            return dynamicSound.State.HasFlag(SoundState.Playing);
        }
        public double Normalize(double min, double max, double value)
        {
            return 2 * ((value - min) / (max - min)) - 1;
        }
        public bool ProcessSpectrogram(GraphicsDevice graphicsDevice)
        {
            double max = double.MinValue;
            double min = double.MaxValue;

            foreach(var item in savedMagnitudeArrays)
            {
                foreach(var val in item)
                {
                    if(val > max)
                    {
                        max = val;
                    }
                    else if(val < min)
                    {
                        min = val;
                    }
                }
            }
            min = Math.Log10(min + 1);
            max = Math.Log10(max + 1);
            
            int yPos = 50;
            int xPos = 100;

            int maxY = 0;
            int x = 0;

            int count = 0;
            int incre = 1;
            int topBound = 45;
            
           

            for (int i = 0;i < savedMagnitudeArrays.Count;i += incre)
            {
                int numBins = savedMagnitudeArrays[i].Length / 2 + 1;
                for (int frequencyBin = DisplayBound; frequencyBin < savedMagnitudeArrays[i].Length / 2 + 1;frequencyBin += incre)
                {
                    double avg = Math.Log10(savedMagnitudeArrays[i][frequencyBin] + 1); 
                    double normalizedValue = Normalize(min, max, avg);
                    var a = ChooseColor(normalizedValue);
                    int size = (int)Math.Pow(Pow, Offset + frequencyBin) + 1;
                    if(size == int.MaxValue)
                    {
                        return false;
                    }
                    if (a.R > Bound)
                    {
                        Texture2D texture = new Texture2D(graphicsDevice, 1, size);
                        Color[] array = new Color[size * 1];
                        for(int colorIndex = 0; colorIndex < array.Length; colorIndex++)
                        {
                            array[colorIndex] = a;
                        }
                        texture.SetData(array);
                        grid.textures.Add((yPos, xPos), texture);
                        grid.Positions.Add((yPos, xPos), new Microsoft.Xna.Framework.Vector2(xPos, yPos));
                    }
                    int val = savedMagnitudeArrays[i].Length / 2 + 1 - frequencyBin;
                    if (val > maxFrequencyBin) maxFrequencyBin = val;
                    if (!grid.FrequencyBinToFrequency.ContainsKey(val)
                        && count > topBound && i == 0)
                    {
                        count = 0;
                        topBound -= 5;
                        grid.FrequencyBinToFrequency.Add(val, val * sampleRate / bufferSize);
                        grid.FrequencyBinToPosition.Add(val, new Vector2(40, yPos));
                    }
                    yPos += size;
                    if (yPos > maxY) maxY = yPos;
                    count++;
                }
                //if (i % (savedMagnitudeArrays.Count / 4) == 0)
                //{
                //    if (!grid.TimeToPosition.ContainsKey(x))
                //    {
                //        grid.TimeToPosition.Add(x, new Vector2(xPos + 35, maxY + 15));
                //        x++;
                //    }
                //}
                yPos = 50;
                xPos++;
            }
            
            FrequencyPos = new Vector2(10, maxY / 2 + 50);
            TimePos = new Vector2(1260 / 2 + 50, maxY + 50);
            return true;
        }

        private Color ChooseColor(double normalizedValue)
        {
            float otherVal = (float)(Math.Pow(normalizedValue, 1.65) * 255); //(float)(Math.Log10(normalizedValue + 1) * 255); //(float)(128 * normalizedValue + 127);
            
            return new Color(
                (int)(otherVal * Multiplier),  // Red channel
                (int)((1 - otherVal) * 255),   // Green decreases as red increases
                (int)(Math.Sqrt(otherVal) * 255) // Add blue for depth
            );
            //return new Color((int)(otherVal * Multiplier), (int)(otherVal * Multiplier), 20);
        }
        
        public void DrawSpectrogram(SpriteBatch spritebatch,SpriteFont font)
        {
            spritebatch.DrawString(font, "Time", TimePos, Color.White);
            spritebatch.DrawString(font, "Frequency", FrequencyPos, Color.White,-(float)Math.PI/2, Microsoft.Xna.Framework.Vector2.Zero, 1, SpriteEffects.None, 0);
            grid.Draw(spritebatch,font,maxFrequencyBin);
        }
    }
}
