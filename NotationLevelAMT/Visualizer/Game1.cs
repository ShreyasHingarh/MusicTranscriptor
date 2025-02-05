using FourierTransform;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using MonoGame.Forms.NET.Controls;

using SharpDX.Direct2D1;

using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;
using Color = Microsoft.Xna.Framework.Color;
using Keys = Microsoft.Xna.Framework.Input.Keys;



namespace Visualizer
{
    internal class Game1 : MonoGameControl
    {
        public STFT stft;
        bool hasRun = false;
        private SpriteFont font;
        Vector2 TimePos = new Vector2(550, 780);
        Vector2 FrequencyPos = new Vector2(1230, 425);
        
        public int windowSize = 4096;
        public int overlapSize = 3814;
        public Func<int, int, double> Function;
        public Game1()
        {
            
        }
        protected override void Initialize()
        {
            Function = STFT.HannWindow;
            font = Editor.Content.Load<SpriteFont>("File");
            stft = new STFT("..\\Trimmed.wav", windowSize, Editor.GraphicsDevice, overlapSize, Function);
            //stft = new STFT("..\\MaryHadALamb.wav", 2048, GraphicsDevice, 1024, STFT.HannWindow); 


            stft.RunAudio();
        }
       
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed 
                || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Application.Exit();
            if (Keyboard.GetState().IsKeyDown(Keys.S) && !hasRun)
            {
                hasRun = true;
                stft.ProcessSpectrogram(Editor.GraphicsDevice);
            }
        }
        bool hasDrawn = false;
        protected override void Draw()
        {
            Editor.spriteBatch.Begin();
            if(!hasDrawn) Editor.GraphicsDevice.Clear(Color.Black);
            if (!hasDrawn && hasRun)
            {
                stft.DrawSpectrogram(Editor.spriteBatch, font, TimePos, FrequencyPos);
                hasDrawn = true;
            }
            Editor.spriteBatch.End();
        }

        internal void HandleUpdates(object? sender, DataArgs e)
        {
            string? updateType = sender as string;
            if (updateType == null) throw new NullReferenceException();
            switch(updateType)
            {
                case "WindowSizeUpdate":
                    break;
                case "OverlapUpdate":
                    break;
                case "Color Bound":
                    break;
                case "Color Multiplier":
                    break;
                case "LogChanged":
                    break;
                case "DisplayBoundUpdate":
                    break;
                case "HannWindow":
                    break;
                case "HammWindow":
                    break;
            }
        }
    }
}
