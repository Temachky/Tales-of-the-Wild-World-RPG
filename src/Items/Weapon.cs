using System.Numerics;

namespace Rog
{
    public abstract class Weapon : Item
    {
        public int Damage;
        public string DamageType;
        Vector2 range;
        Sprite texture;
        public Weapon(int Damage, string DamageType, Vector2 range, Sprite texture)
        {
            this.Damage = Damage;
            this.DamageType = DamageType;
            this.range = range;
            this.texture = texture;
        }
        public void UpdatePositionToPlayer(float x, float y)
        {
            texture.pos.X = x;
            texture.pos.Y = y;
        }
    }
}