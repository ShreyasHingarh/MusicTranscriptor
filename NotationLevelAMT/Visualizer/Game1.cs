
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
        One,
        Five,
        Ten,
        TwentyFive,
    }

    internal class Game1 : MonoGameControl
    {
        public static STFT stft;
        static bool? hasRun = false;
        private SpriteFont font;
        static EventHandler updateInside;
        
        public static EventHandler FileHandler;
        static Data Default = new Data(4096, 3800, STFT.HannWindow, "..\\Trimmed.wav", 1.25,FrequencySize.One, 5, false);
        static GraphicsDevice GraphicsDevice;
        public Game1()
        {

        }
        protected override void Initialize()
        {
            GraphicsDevice = Editor.GraphicsDevice;
            font = Editor.Content.Load<SpriteFont>("File");
            stft = new STFT(Default,GraphicsDevice);
            stft.RunAudio();
        }
       
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed 
                || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Application.Exit();
            if (hasRun == false)
            {
                hasRun = true;
                if(!stft.ProcessSpectrogram(Editor.GraphicsDevice))
                {
                    hasRun = null;
                }
                GC.Collect();
            }
        }
        protected override void Draw()
        {
            Editor.spriteBatch.Begin();
            if (hasRun != true)
            {
            //    Editor.spriteBatch.DrawString(font, "Loading...", new Vector2(1260/2, 806/2), Color.Black,0,new Vector2(60,20),1,SpriteEffects.None,0);
            }
            else
            {
                Editor.GraphicsDevice.Clear(Color.Black);
                stft.DrawSpectrogram(Editor.spriteBatch, font);
            }
            Editor.spriteBatch.End();
        }
        static void Listener(object? obj, EventArgs args)
        {
            if (obj is Data data)
            {
                stft = new STFT(data, GraphicsDevice);
                if (!stft.hasBeenSetUp)
                {
                    hasRun = null;
                    FileHandler?.Invoke(null, EventArgs.Empty);
                    return;
                }
                stft.RunAudio();
                hasRun = false;
                GC.Collect();
            }
        }
        public void updateHandler(object? obj, EventArgs args)
        {
            updateInside?.Invoke(obj, args);
        }
    }
}
