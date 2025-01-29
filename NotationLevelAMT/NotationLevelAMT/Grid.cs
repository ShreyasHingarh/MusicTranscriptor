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
        public Dictionary<Vector2, Texture2D> textures;
        public Dictionary<Vector2,Color> Colors;
        public int PixelSize;
        public int Width;
        public int Height;
        public Grid(int width, int height, GraphicsDevice graphicsDevice, int size)
        {
            PixelSize = size;
            textures = new Dictionary<Vector2, Texture2D>();
            Colors = new Dictionary<Vector2, Color>();
            for (int i = 0; i < height;i++)
            {
                Textures[i] = new Texture2D[width];
                ColorsForTexture[i] = new Color[width];
                for (int j = 0;j < width; j++)
                {
                   Textures[i][j] = new Texture2D(graphicsDevice, PixelSize, PixelSize);
                }
            } 
        }
        public void Draw(SpriteBatch sprite, int startX, int startY, Rectangle boundry)
        {
            int xPos = startX;
            int yPos = startY;
            int count = 0;
            for (int i = 0; i < Textures.Length; i++)
            {
                for (int j = 0; j < Textures[i].Length; j++)
                {
                    if (yPos / PixelSize < boundry.Y || yPos / PixelSize > boundry.Y + boundry.Height)
                    {
                        yPos += PixelSize;
                        continue;
                    }
                    //Console.WriteLine(ColorsForTexture[i][j]);
                    Color[] arry = new Color[PixelSize * PixelSize];
                    for(int k = 0; k < arry.Length; k++)
                    {
                        arry[k] = ColorsForTexture[i][j];
                    }
                    Textures[i][j].SetData(arry);
                    
                    sprite.Draw(Textures[i][j], new Vector2(xPos, yPos), Color.White);
                    yPos += PixelSize;
                    count++;
                }
                xPos += PixelSize;
                yPos = startY;
            }
            ;
        }
    }
}
