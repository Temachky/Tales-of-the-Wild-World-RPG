using System.Net.Mime;
using Microsoft.Xna.Framework.Graphics;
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
            bounds.X = pos.X;
            bounds.Y = pos.Y;
        }
    }
}