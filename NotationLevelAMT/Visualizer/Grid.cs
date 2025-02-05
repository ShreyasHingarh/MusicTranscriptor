using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using SharpDX.Direct3D9;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Color = Microsoft.Xna.Framework.Color;

namespace FourierTransform
{
    internal class Grid
    {
        public Dictionary<(int, int), Texture2D> textures;
        public Dictionary<(int, int), Vector2> Positions;
        public Dictionary<int, double> FrequencyBinToFrequency;
        public Dictionary<int, Vector2> FrequencyBinToPosition;
        public int PixelSize;
        public Grid(GraphicsDevice graphicsDevice, int size)
        {
            PixelSize = size;
            textures = new Dictionary<(int, int), Texture2D>();
            Positions = new Dictionary<(int, int), Vector2>();
            FrequencyBinToFrequency = new Dictionary<int, double>();
            FrequencyBinToPosition = new Dictionary<int, Vector2>();
        }
        public void Draw(SpriteBatch sprite,SpriteFont font)
        {
            if (Positions.Count == 0) return;
            var a = new Vector2(10, 0);
           
            foreach (var item in textures.Keys)
            {
                sprite.Draw(textures[item], Positions[item], Color.White);
            }

            int index = 1;
            foreach (var item in FrequencyBinToPosition)
            {
                if(FrequencyBinToFrequency.ContainsKey(index))
                {
                    sprite.DrawString(font, $"{FrequencyBinToFrequency[index]}", FrequencyBinToPosition[index], Color.White);
                }
                index = index > 9 ? index += 10 : index += 1;
            }
            ;
        }
    }
}
