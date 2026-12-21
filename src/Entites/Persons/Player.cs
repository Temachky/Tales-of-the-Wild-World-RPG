using System;
using Microsoft.Xna.Framework;

namespace Rog
{
    public class Player : Entity, IMovable
    {
        int Strenght, Dexterity, Endurance, ActionPoints;
        bool IsMoving = false;
        Vector2 targetPos = Vector2.Zero;
        public bool TurnWasMade;

        public Player(EntitySprite sprite, Health health, Bounds bounds, Inventory inventory, String Name) : base(sprite, health, bounds, inventory, Name)
        {
            Strenght = 0;
            Dexterity = 0;
            Endurance = 0;
            Team = true;
            TurnWasMade = false;
            inventory.RegistryItems(new WoodenSword());
        }

        public void Move(Tile[,] tiles)
        {
            Vector2 currentPos = new Vector2(sprite.pos.X, sprite.pos.Y);

            if (EquipmentState.IsLeftClick())
            {
                foreach (Tile tile in tiles)
                {
                    if (tile.bounds.Contains(Global._camera.ScreenToWorld(EquipmentState.Mstate.Position.ToVector2())))
                    {
                        targetPos = new Vector2(tile.pos.X + 25, tile.pos.Y - 75);
                        IsMoving = true;
                    }
                }
            }

            if (IsMoving)
            {
                currentPos = Vector2.Lerp(currentPos, targetPos, 0.1f);

                sprite.pos.X = currentPos.X;
                sprite.pos.Y = currentPos.Y;

                if (Vector2.Distance(currentPos, targetPos) < 1f)
                {
                    sprite.pos.X = targetPos.X;
                    sprite.pos.Y = targetPos.Y;
                    IsMoving = false;
                }
            }
        }

        public void AlwaysUpdate(Tile[,] tiles)
        {
            foreach(Item item in inventory.items)
            {
                (item as Weapon)?.ItemUpdateLogic(sprite.pos.X, sprite.pos.Y);    
            }
            Move(tiles);
            bounds.BoundsToTexturePos(sprite.pos.X, sprite.pos.Y);
        }

        public void UpdateInMyTurn()
        {

        }

        public void Attack(Entity entity) => entity.health.TakeDamage(Strenght);
    }
}