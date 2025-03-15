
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
        public static STFT stft;
        static bool? hasRun = false;
        private static SpriteFont font;
        private static int windowSize;
        private static int overlapSize;
        private static Func<int, int, double> Function;
        private static string FilePath;
        private static double Pow;
        private static double Offset;
        private static double Multiplier;
        private static int Bound;
        private static int DisplayBound;
        static EventHandler updateInside;

        public static EventHandler FileHandler;
        static Data Default = new Data(4096, 3814, STFT.HannWindow, "..\\Trimmed.wav", 1.035, -950, 1.7, 100, 800);
        static GraphicsDevice GraphicsDevice;
        public Game1()
        {

        } 
        public static bool SetUpGame(Data data)
        {
            if ((data.windowSize > windowSize) && data.Offset == Offset) return false; 
            windowSize = data.windowSize;
            overlapSize = data.overlapSize;
            Function = data.Function;
            FilePath = data.FilePath;
            Pow = data.Pow;
            Offset = data.Offset;
            Multiplier = data.Multiplier;
            Bound = data.Bound;
            DisplayBound = data.DisplayBound;
            return true;
        }
        protected override void Initialize()
        {
            SetUpGame(Default);
            GraphicsDevice = Editor.GraphicsDevice;
            font = Editor.Content.Load<SpriteFont>("File");
            stft = new STFT(FilePath, windowSize, Editor.GraphicsDevice, overlapSize, Function,
                Pow, Offset, Multiplier, Bound, DisplayBound);
            stft.RunAudio();
            updateInside += Listener;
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
                Editor.spriteBatch.DrawString(font, "Loading...", new Vector2(1260/2, 806/2), Color.Black,0,new Vector2(60,20),1,SpriteEffects.None,0);
            }
            else
            {
                Editor.GraphicsDevice.Clear(Color.Black);
                stft.DrawSpectrogram(Editor.spriteBatch, font);
            }
            Editor.spriteBatch.End();
        }
        static void Listener(object? obj, EventArgs a)
        {
            if (!SetUpGame(obj as Data))
            {
                hasRun = null; 
                return;
            }
            stft = new STFT(FilePath, windowSize, GraphicsDevice, overlapSize, Function,
            Pow, Offset, Multiplier, Bound, DisplayBound);
            if(!stft.hasBeenSetUp)
            {
                hasRun = null;
                FileHandler?.Invoke(null, EventArgs.Empty);
                return;
            }
            stft.RunAudio();
            hasRun = false;
            GC.Collect();
        }
        public void updateHandler(object? obj, EventArgs args)
        {
            updateInside?.Invoke(obj, args);
        }
    }
}
