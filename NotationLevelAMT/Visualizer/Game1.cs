
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using MonoGame.Forms.NET.Controls;

using SharpDX.Direct2D1;
using SharpDX.MediaFoundation;

using static System.Runtime.InteropServices.JavaScript.JSType;

using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;
using Color = Microsoft.Xna.Framework.Color;
using Keys = Microsoft.Xna.Framework.Input.Keys;



namespace Visualizer
{
    public enum FrequencySize
    {
        One = 1,
        Five = 5,
        Ten = 10,
        TwentyFive = 25,
    }

    internal class Game1 : MonoGameControl
    {
        public static STFT stft;
        public static bool IsPaused = false;
        private SpriteFont font;
        static EventHandler updateInside;

        public static int maxLength = 700;
        public static int startPos = 750;

        public static EventHandler FileHandler;
        static Data Default = new Data(4096, 3800, STFT.HannWindow, "..\\scale.wav", 1.25,FrequencySize.One, 5, false);
        static GraphicsDevice GraphicsDevice;
        public Game1()
        {
        }
        protected override void Initialize()
        {
            GraphicsDevice = Editor.GraphicsDevice;
            font = Editor.Content.Load<SpriteFont>("File");
            stft = new STFT(Default,Editor.GraphicsDevice, maxLength, startPos);
            updateInside += Listener;
        }
       
        protected override void Update(GameTime gameTime)
        {
            if (IsPaused) return;
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed 
                || Keyboard.GetState().IsKeyDown(Keys.Escape)) Application.Exit();

            if (stft != null && stft.hasBeenSetUp)
            {
                stft.UpdateVisualization();
            }
            

        }
        protected override void Draw()
        {
            if (IsPaused) return;
            Editor.spriteBatch.Begin();
            if(stft.IsAudioPlaying() || stft.IsAudioPaused())
            {
                Editor.GraphicsDevice.Clear(Color.Black);
                stft.DrawSpectrogram(Editor.spriteBatch, font);
            }
            else
            {
                Editor.spriteBatch.DrawString(font, "Loading", new Vector2(50, 50), Color.Black);
            }
            Editor.spriteBatch.End();
        }
        static void Listener(object? obj, EventArgs args)
        {
            if (obj is FrequencySize size)
            {
                Data data = stft.currentData.CreateCopy();
                stft.Restart();
                data.frequencySize = size;
                stft = new STFT(data, GraphicsDevice, maxLength, startPos);
                if (!stft.hasBeenSetUp)
                {
                    FileHandler?.Invoke(null, EventArgs.Empty);
                    return;
                }
                GC.Collect();
            }
            else if(obj is bool scale)
            {
                Data data = stft.currentData.CreateCopy();
                stft.Restart();
                data.Scale = scale;
                stft = new STFT(data, GraphicsDevice, maxLength, startPos);
                if (!stft.hasBeenSetUp)
                {
                    FileHandler?.Invoke(null, EventArgs.Empty);
                    return;
                }
                GC.Collect();
            }
            else if (obj is int time)
            {
                Data data = stft.currentData.CreateCopy();
                stft.Restart();
                data.TimeToDisplay = time;
                stft = new STFT(data, GraphicsDevice, maxLength, startPos);
                if (!stft.hasBeenSetUp)
                {
                    FileHandler?.Invoke(null, EventArgs.Empty);
                    return;
                }
                GC.Collect();
            }
            else if (obj is string path)
            {
                Data data = stft.currentData.CreateCopy();
                stft.Restart();
                data.FilePath = path;
                stft = new STFT(data, GraphicsDevice, maxLength, startPos);
                if (!stft.hasBeenSetUp)
                {
                    FileHandler?.Invoke(null, EventArgs.Empty);
                    return;
                }
                GC.Collect();
            }
        }
        public void updateHandler(object? obj, EventArgs args)
        {
            updateInside?.Invoke(obj, args);
        }
    }
}
