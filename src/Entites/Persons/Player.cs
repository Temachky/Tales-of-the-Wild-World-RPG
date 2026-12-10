using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Rog
{
    public class Player : Entity, IMovable
    {
        int Strenght, Dexterity, Endurance, ActionPoints;

        public Player(EntitySprite sprite, Health health, Bounds bounds, Inventory inventory, String Name) : base(sprite, health, bounds, inventory, Name)
        {
            Strenght = 0;
            Dexterity = 0;
            Endurance = 0;
        }

        public void Move(RectangleF pos)
        {
            sprite.pos.X = MathHelper.Lerp(sprite.pos.X, pos.X, 0.5f);
            sprite.pos.Y = MathHelper.Lerp(sprite.pos.Y, pos.Y, 0.5f);
        }       

        public void AlwaysUpdate()
        {
            bounds.BoundsToTexturePos(sprite.pos.X, sprite.pos.Y);
        }

        public void UpdateInMyTurn()
        {
            
        }
        public void Attack(Entity entity) => entity.health.TakeDamage(Strenght);
    }
}