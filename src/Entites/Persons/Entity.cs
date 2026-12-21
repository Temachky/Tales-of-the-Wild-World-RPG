using System;
using Microsoft.Xna.Framework;

namespace Rog
{
    public class Entity
    {
        public EntitySprite sprite;
        public Health health;
        public Bounds bounds;
        public Inventory inventory;
        public String Name;
        public bool Team;

        public Entity(EntitySprite sprite, Health health, Bounds bounds, Inventory inventory, String Name)
        {
            this.sprite = sprite;
            this.health = health;
            this.bounds = bounds;
            this.inventory = inventory;
            this.Name = Name;
        }

        public virtual void DrawEntity()
        {
            Global._spriteBatch.Draw(sprite.texture, (Rectangle)sprite.pos, Color.White);
        }
        
        public virtual void DrawInventory()
        {
            foreach(Item item in inventory.items)
            {
                (item as Weapon)?.DrawWeapon();
            }
        }
        
    }
}