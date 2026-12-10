using MonoGame.Extended;

namespace Rog
{
    public class Bounds
    {
        // отвечает за хитбокс
        public RectangleF bounds;
        public Bounds(float width, float height)
        {
            bounds = new RectangleF(0, 0, width, height);
        }
        public void BoundsToTexturePos(float x, float y)
        {
            bounds.X = x;
            bounds.Y = y;
        }
    }
}