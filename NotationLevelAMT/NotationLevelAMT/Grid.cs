using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using SharpDX.Direct3D9;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourierTransform
{
    internal class Grid
    {
        public Dictionary<(int, int), Texture2D> textures;
        public Dictionary<(int, int), Vector2> Positions;
        public int PixelSize;
        public Grid(GraphicsDevice graphicsDevice, int size)
        {
            PixelSize = size;
            textures = new Dictionary<(int, int), Texture2D>();
            Positions = new Dictionary<(int, int), Vector2>();
        }
        public void Draw(SpriteBatch sprite, int startX, int startY, Rectangle boundry)
        {
            int xPos = startX;
            int yPos = startY;
            int count = 0;
            foreach(var item in textures.Keys)
            {
                sprite.Draw(textures[item], Positions[item], Color.White);
            }
        }
    }
}
