using System;

namespace Rog
{
    public class Entity
    {
        protected EntitySprite sprite;
        protected Health health;
        protected Bounds bounds;
        protected Inventory inventory;
        protected String Name;

        public Entity(EntitySprite sprite, Health health, Bounds bounds, Inventory inventory, String Name)
        {
            this.sprite = sprite;
            this.health = health;
            this.bounds = bounds;
            this.inventory = inventory;
            this.Name = Name;
        }
    }
}