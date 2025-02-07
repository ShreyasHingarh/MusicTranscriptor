using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using SharpDX.Direct3D9;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Color = Microsoft.Xna.Framework.Color;

namespace Visualizer
{
    internal class Grid
    {
        public Dictionary<(int, int), Texture2D> textures;
        public Dictionary<(int, int), Vector2> Positions;
        public Dictionary<int, double> FrequencyBinToFrequency;
        public Dictionary<int, Vector2> TimeToPosition;
        public Dictionary<int, Vector2> FrequencyBinToPosition;
        public int PixelSize;
        public Grid(GraphicsDevice graphicsDevice, int size)
        {
            PixelSize = size;
            textures = new Dictionary<(int, int), Texture2D>();
            Positions = new Dictionary<(int, int), Vector2>();
            FrequencyBinToFrequency = new Dictionary<int, double>();
            FrequencyBinToPosition = new Dictionary<int, Vector2>();
            TimeToPosition = new Dictionary<int, Vector2>();
        }


        public void Draw(SpriteBatch sprite,SpriteFont font, int maxFrequencyBin)
        {
            if (Positions.Count == 0) return;

            foreach (var item in textures.Keys)
            {
                sprite.Draw(textures[item], Positions[item], Color.White);
            }

            for(int i = 0;i < maxFrequencyBin;i++)
            {
                if(FrequencyBinToFrequency.ContainsKey(i))
                {
                    sprite.DrawString(font, $"{FrequencyBinToFrequency[i]}", FrequencyBinToPosition[i], Color.White);
                }
            }
            foreach(var item in TimeToPosition)
            {
                sprite.DrawString(font, $"{item.Key}", item.Value, Color.White);
            }
        }
    }
}
