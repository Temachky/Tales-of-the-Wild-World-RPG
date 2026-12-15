using Microsoft.Xna.Framework;

namespace Rog
{
    public class Enemy : Entity, IMovable
    {
        public Enemy(EntitySprite sprite, Health health, Bounds bounds, Inventory inventory, string Name) : base(sprite, health, bounds, inventory, Name)
        {
        }

        public void Move(Tile[,] tiles)
        {
            
        }
        public override void DrawEntity()
        {
            Global._spriteBatch.Draw(sprite.texture, (Rectangle) sprite.pos, Color.Red);
        }
    }
}