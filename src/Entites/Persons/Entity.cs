using System;

namespace Rog
{
    public class Entity
    {
        public EntitySprite sprite;
        public Health health;
        public Bounds bounds;
        public Inventory inventory;
        public String Name;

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