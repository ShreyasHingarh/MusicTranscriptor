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
        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";

            IsMouseVisible = true;
        }
        
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            graphics.PreferredBackBufferWidth = 1500;
            graphics.PreferredBackBufferHeight = 1000;
            graphics.ApplyChanges();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            
            
            stft = new STFT("..\\MaryHadALamb.wav", 2048, GraphicsDevice, 1024, STFT.HannWindow); //2048, 1024
            stft.RunAudio();
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            if (!hasRun)
            {
                GraphicsDevice.Clear(Color.White);
                
                stft.DrawSpectrogram(spriteBatch, Content.Load<SpriteFont>("File"), 30, 30);
                // TODO: Add your drawing code here
                hasRun = true;
            }
            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
