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
        public float AnimationOffset;
        public float target;
        public Vector2 MapPos;
        public Tile(Texture2D tex, RectangleF pos, string tileType, RectangleF bounds) : base(tex, pos)
        {
            this.tileType = tileType;
            this.bounds = bounds;
            AnimationOffset = 0;
        }

        public void BoundsCoorToTexture()
        {
            bounds.X = pos.X + 15;
            bounds.Y = pos.Y + 25;
        }
        public void AnimateTileOnCLick(Vector2 vector)
        {   
            target = bounds.Contains(vector) ? 10 : 0;
            AnimationOffset = MathHelper.Lerp(AnimationOffset, target, 0.15f);
        }
        public Vector2 GetCoordinates(Vector2 vector)
        {
            return bounds.Contains(vector) ? new Vector2(pos.X, pos.Y) : vector;
        }
    }
}
