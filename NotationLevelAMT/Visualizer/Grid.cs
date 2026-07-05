using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using SharpDX.Direct3D9;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

using static System.Net.Mime.MediaTypeNames;

using Color = Microsoft.Xna.Framework.Color;

namespace Visualizer
{
    internal class Column
    {
        public Dictionary<int, Texture2D> textures;
        public Dictionary<int, int> yPositions;
        public int XValue;
        public Column? Next;
        public Column(int x)
        {
            textures = new Dictionary<int, Texture2D>();
            yPositions = new Dictionary<int, int>();
            XValue = x;
            Next = null;
        }
        public Column(int x, Dictionary<int, Texture2D> tex, Dictionary<int, int> yPos)
        {
            textures = tex;
            yPositions = yPos;
            XValue = x;
            Next = null;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            foreach(var item in textures.Keys)  
            {
                spriteBatch.Draw(textures[item], new Vector2(XValue, yPositions[item]), Color.White);
            }
        }
    }
    internal class Grid
    {
        public Column? Head;
        public Column? Tail;
        private int Length;
        private int MaxLength;
        private int StartPosition;

        
        public Dictionary<int, Vector2> TimeToPosition;
        public Grid(GraphicsDevice graphicsDevice, int max, int start)
        {
            TimeToPosition = new Dictionary<int, Vector2>();
            MaxLength = max;
            StartPosition = start;
        }
        public void Clear()
        {
            Head = null;
            Length = 0;
            Tail = null;
        }
        public void Update(Column column)
        {
            if (Length >= MaxLength)
            {
                RemoveHead();
            }
            column.XValue = (Head == null ? StartPosition : Tail.XValue);
            AddColumn(column);
            Length++;
        }
      
        public void AddColumn(Column column)
        {
            if (Head == null)
            {
                Head = column;
                Tail = column;
            }
            else if (Head == Tail)
            {
                Tail = column;
                Head.Next = Tail;
                Head.XValue--;
            }
            else
            {
                Tail.Next = column;
                Tail = Tail.Next;
                var a = Head;
                while (a != Tail)
                {
                    a.XValue--;
                    a = a.Next;
                }
            }
        }
      
        public void RemoveHead()
        {
            Head = Head.Next;
        }

        public void Draw(SpriteBatch sprite,SpriteFont font, int maxFrequencyBin)
        {
            if (Length == 0) return;

            var a = Head;
            while(a != null) 
            {
                a.Draw(sprite);
                a = a.Next;
            }
        }
    }
}
