using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace Rog
{
    public class EntitySprite : Sprite
    {
        // отвечает за спрайт, ео позицию (координаты и колонка с рядом)
        public Vector2 TilePos;
        public EntitySprite(Texture2D texture, RectangleF position, Vector2 TilePos) : base(texture, position)
        {
            this.TilePos = TilePos;
        }
    }
}