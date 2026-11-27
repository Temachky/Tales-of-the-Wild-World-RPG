using System.Net.Mime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;

namespace Rog
{
    public class Tile : Sprite
    {
        public string tileType;
        public RectangleF bounds;
        public Tile(Texture2D tex, RectangleF pos, string tileType, RectangleF bounds) : base(tex, pos)
        {
            this.tileType = tileType;
            this.bounds = bounds;
        }

        public void BoundsCoorToTexture()
        {
            bounds.X = pos.X + 15;
            bounds.Y = pos.Y + 25;
        }
    }
}