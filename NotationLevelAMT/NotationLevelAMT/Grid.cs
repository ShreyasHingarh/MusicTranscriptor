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
        public Texture2D[][] Textures;
        public Color[][] ColorsForTexture;
        public Grid(int width, int height, GraphicsDevice graphicsDevice)
        {
            Textures = new Texture2D[height][];
            ColorsForTexture = new Color[height][];
            for (int i = 0; i < height;i++)
            {
                Textures[i] = new Texture2D[width];
                ColorsForTexture[i] = new Color[width];
                for (int j = 0;j < width; j++)
                {
                    Textures[i][j] = new Texture2D(graphicsDevice, 1, 1);
                }
            } 
        }
        public void Draw(SpriteBatch sprite, int startX, int startY)
        {
            int xPos = startX;
            int yPos = startY;
            for (int i = 0; i < Textures.Length; i++)
            {
                for (int j = 0; j < Textures[i].Length; j++)
                {
                    //Console.WriteLine(ColorsForTexture[i][j]);
                    Textures[i][j].SetData(new Color[] { ColorsForTexture[i][j] });//, ColorsForTexture[i][j], ColorsForTexture[i][j], ColorsForTexture[i][j] });
                    sprite.Draw(Textures[i][j], new Vector2(xPos, yPos), Color.White);
                    xPos += 1;
                }
                xPos = startX;
                yPos += 1;
            }
        }
    }
}
