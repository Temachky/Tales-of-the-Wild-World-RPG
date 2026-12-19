using Microsoft.Xna.Framework;
using Newtonsoft.Json;

namespace Rog
{
    public abstract class Weapon : Item
    {
        public int Damage;
        internal Global.DamageTypes damageType;
        public Vector2 range;
        public Sprite texture;
        public About about;

        public virtual void UpdatePositionToPlayer(float x, float y)
        {
            texture.pos.X = x;
            texture.pos.Y = y;
        }

        public virtual void DrawWeapon()
        {
            Global._spriteBatch.Draw(texture.texture, (Rectangle)texture.pos, Color.White);
        }

        public virtual void ItemUpdateLogic(float x, float y)
        {
            UpdatePositionToPlayer(x, y);
        }
    }
}