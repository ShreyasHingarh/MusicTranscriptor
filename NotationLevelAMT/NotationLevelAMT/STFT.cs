using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics.IntegralTransforms;
using MathNet.Numerics;
namespace FourierTransform
{

    internal class STFT
    {
        private DynamicSoundEffectInstance dynamicSound;
        private Stream audioStream;
        private BinaryReader reader;
        private byte[] buffer;
        private int bufferSize; //other words: frame size i hope lol
        private int hopsize;
        private double[] windowingFunction;
        private int sampleRate;
        public List<double[]> savedMagnitudeArrays;
        Texture2D texture;
        Grid grid;


        public STFT(string filePath, int windowSize, GraphicsDevice device, int overlapSize, Func<int, int, double> WindowFunction)
        {
            savedMagnitudeArrays = new List<double[]>();
            grid = new Grid(device,1); 
            //grid = new Grid(257 * 2, 512 * 2, device,1); //1724,1025
            //grid = new Grid(513 * 2, 863 * 2, device, 1);
            audioStream = TitleContainer.OpenStream(filePath);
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
                else
                {
                    break;
                }
                bytesRead = reader.Read(buffer, 0, bufferSize);
            }
            GC.Collect();
              ;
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
        public void ProcessSpectrogram(GraphicsDevice graphicsDevice, int Bound)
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
            
            int xPos = 10;
            int yPos = 10;
            int count = 0;
            int incre = 1;
            double minFreq = 20;  // Lower bound of human hearing
            double maxFreq =  / 2;  // Nyquist limit
            int numBins = savedMagnitudeArrays[i].Length;
            for (int i = 0;i < savedMagnitudeArrays.Count;i += incre)
            {
                for(int j = 0;j < savedMagnitudeArrays[i].Length / 2 + 1;j += incre)
                {
                    double avg = Math.Log10(savedMagnitudeArrays[i][j] + 1);
                    /*
                     * //avg every 2 by 2 square, 
                    if (i == savedMagnitudeArrays.Count - 1)
                    {
                        avg = savedMagnitudeArrays[i][j];
                    }
                    else if (j == savedMagnitudeArrays[i].Length - 1)
                    {
                        avg = (savedMagnitudeArrays[i][j] + savedMagnitudeArrays[i + 1][j]) / 2;
                    }
                    else
                    {
                        avg = (savedMagnitudeArrays[i][j] + savedMagnitudeArrays[i + 1][j] + savedMagnitudeArrays[i][j + 1] + savedMagnitudeArrays[i + 1][j + 1]) / 4;
                    }
                    */
                    double normalizedValue = Normalize(min, max, avg);
                    var a = ChooseColor(normalizedValue);
                    if (a.R > Bound)
                    {
                        count++;
                        Texture2D texture = new Texture2D(graphicsDevice, 1, 1);
                        Color[] array = new Color[incre * incre];
                        for(int colorIndex = 0; colorIndex < array.Length; colorIndex++)
                        {
                            array[colorIndex] = a;
                        }
                        texture.SetData(array);
                        grid.textures.Add((xPos, yPos), texture);
                        grid.Positions.Add((xPos, yPos), new Microsoft.Xna.Framework.Vector2(yPos, xPos));
                    }
                    xPos++;
                }
                xPos = 10;
                yPos++;
            }
            Console.WriteLine(count);
        }

        int num = 0;
        int a = 0;
        double Multiplier = 3.7;
        private Color ChooseColor(double normalizedValue)
        {
            float otherVal = (float)(Math.Pow(normalizedValue, 2.2) * 255); //(float)(Math.Log10(normalizedValue + 1) * 255); //(float)(128 * normalizedValue + 127);
            /*if ((int)otherVal == 0)
            //{
            //    num++;
            //}
            //a++;
            //Console.WriteLine(otherVal);
            */
            return new Color(
                (int)(otherVal * Multiplier),  // Red channel
                (int)((1 - otherVal) * 255),   // Green decreases as red increases
                (int)(Math.Sqrt(otherVal) * 255) // Add blue for depth
            );
            //return new Color((int)(otherVal * Multiplier), (int)(otherVal * Multiplier), 20);
        }

        public void DrawSpectrogram(SpriteBatch spritebatch,SpriteFont font, int startX, int startY,Rectangle rect)
        {
            //spritebatch.DrawString(font, "Time", new Microsoft.Xna.Framework.Vector2(900, 900), Color.Black);
            //spritebatch.DrawString(font, "Frequency", new Microsoft.Xna.Framework.Vector2(450, 450), Color.Black, 90, Microsoft.Xna.Framework.Vector2.Zero, 1, SpriteEffects.None, 0);
            Console.WriteLine(num);
            Console.WriteLine(a);
            grid.Draw(spritebatch, startX, startY,rect);
        }
    }
}
