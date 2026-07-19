using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using MonoGame.Forms.NET.Controls;

using SharpDX.Direct2D1;
using SharpDX.X3DAudio;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;
using Color = Microsoft.Xna.Framework.Color;
using Keys = Microsoft.Xna.Framework.Input.Keys;
using SpriteBatch = Microsoft.Xna.Framework.Graphics.SpriteBatch;

namespace Visualizer
{
    internal class SheetDisplay : MonoGameControl
    {
        private GraphicsDeviceManager graphics;
        public SheetMusic? music;

        Texture2D pixel;
        public SheetDisplay()
        {
            
        }        
        protected override void Initialize()
        {
            Editor.spriteBatch = new SpriteBatch(Editor.GraphicsDevice);

            pixel = new Texture2D(Editor.GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
        }
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed
                || Keyboard.GetState().IsKeyDown(Keys.Escape)) Application.Exit();
        }
        protected override void Draw()
        {
            Editor.GraphicsDevice.Clear(Color.Cornsilk);

            Editor.spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            var sheet = music ?? SheetMusic.CreateEmpty("No transcription");
            sheet.Display(Editor.spriteBatch, new Vector2(Editor.GraphicsDevice.Viewport.Width, Editor.GraphicsDevice.Viewport.Height),
                pixel /*, noteHeadTex */);

            Editor.spriteBatch.End();
        }

    }
}
