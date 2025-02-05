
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
        static bool hasRun = false;
        private static SpriteFont font;
        static Vector2 TimePos = new Vector2(550, 680);
        static Vector2 FrequencyPos = new Vector2(30, 425);
        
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
        static Data Default = new Data(4096, 3814, STFT.HannWindow, "..\\Trimmed.wav", 1.035, -950, 1.7, 60, 800);
        static GraphicsDevice GraphicsDevice;
        public Game1()
        {

        } 
        public static bool SetUpGame(Data data)
        {
            if ((data.windowSize > windowSize || data.overlapSize > overlapSize) && data.Offset == Offset) return false; 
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
            if (!hasRun)
            {
                hasRun = true;
                stft.ProcessSpectrogram(Editor.GraphicsDevice);
                GC.Collect();
            }
        }
        protected override void Draw()
        {
            Editor.spriteBatch.Begin();
            if (!hasRun)
            {
                Editor.spriteBatch.DrawString(font, "Loading", new Vector2(300, 500), Color.Black);
            }
            else
            {
                Editor.GraphicsDevice.Clear(Color.Black);
                stft.DrawSpectrogram(Editor.spriteBatch, font, TimePos, FrequencyPos);
            }
            Editor.spriteBatch.End();
        }
        static void Listener(object? obj, EventArgs a)
        {
            if (!SetUpGame(obj as Data)) return;
            stft = new STFT(FilePath, windowSize, GraphicsDevice, overlapSize, Function,
                Pow, Offset, Multiplier, Bound, DisplayBound);
            stft.RunAudio();
            hasRun = false;
        }
        public void updateHandler(object? obj, EventArgs args)
        {
            updateInside?.Invoke(obj, args);
        }
    }
}
