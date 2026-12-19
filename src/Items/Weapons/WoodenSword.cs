using MonoGame.Extended;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Rog
{
    public class WoodenSword : Weapon
    {
        public WoodenSword()
        {
            Damage = 10;
            damageType = Global.DamageTypes.MELLE;
            range = new Vector2(1, 1);
            about = new About("WoodenSword", "Sword that have Grisha Power");
            texture = new Sprite(Global.Content.Load<Texture2D>("wooden_sword"), new RectangleF(0, 0, 50, 50));
        }
    }
}