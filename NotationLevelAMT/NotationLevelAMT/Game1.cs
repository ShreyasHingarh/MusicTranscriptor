using FourierTransform;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using SharpDX.Multimedia;

using System;
using System.IO;
using System.Reflection.Metadata;

namespace NotationLevelAMT
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        STFT stft;
        bool hasRun = false;
        private SpriteFont font;
        Vector2 point = new Vector2();

        Vector2 TimePos = new Vector2(550, 780);
        Vector2 FrequencyPos = new Vector2(1230, 425);
        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";

            IsMouseVisible = true;
        }
        
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            graphics.PreferredBackBufferWidth = 1800;
            graphics.PreferredBackBufferHeight = 900;
            graphics.ApplyChanges();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            font = Content.Load<SpriteFont>("File");
            stft = new STFT("..\\Trimmed.wav", 4096, GraphicsDevice,3814, STFT.HannWindow);
            //stft = new STFT("..\\MaryHadALamb.wav", 2048, GraphicsDevice, 1024, STFT.HannWindow); 

            
            stft.RunAudio();
           
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            if (Keyboard.GetState().IsKeyDown(Keys.S) && !hasRun)
            {
                hasRun = true;
                stft.ProcessSpectrogram(GraphicsDevice, 60);
            }
            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            
                GraphicsDevice.Clear(Color.Black);
                
                stft.DrawSpectrogram(spriteBatch, font, TimePos,FrequencyPos);
                // TODO: Add your drawing code here
             
            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
