using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Rog
{
    public class Enemy : Entity, IMovable
    {
        public bool TurnWasMade;
        bool IsMoving = false;
        Vector2 targetPos = Vector2.Zero;

        public Enemy(EntitySprite sprite, Health health, Bounds bounds, Inventory inventory, string Name) : base(sprite, health, bounds, inventory, Name)
        {
            Team = false;
            TurnWasMade = false;
        }

        public void Move(Tile[,] tiles)
        {
            Vector2 currentPos = new Vector2(sprite.pos.X, sprite.pos.Y);

            if (EquipmentState.Kstate.IsKeyDown(Keys.L) && !IsMoving)
            {
                Vector2 ChooseTile = new Vector2(Random.Shared.Next(0, tiles.GetUpperBound(0) + 1), Random.Shared.Next(0, tiles.GetUpperBound(1) + 1));
                foreach (Tile tile in tiles)
                {
                    if (ChooseTile.X == tile.MapPos.X && ChooseTile.Y == tile.MapPos.Y && tile.IsVisible)
                    {
                        targetPos = new Vector2(tile.pos.X + 25, tile.pos.Y - 75);
                        IsMoving = true;
                        break;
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

        public override void DrawEntity()
        {
            Global._spriteBatch.Draw(sprite.texture, (Rectangle)sprite.pos, Color.Red);
        }

        public void UpdateInMyTurn()
        {

        }

        public void AlwaysUpdate(Tile[,] tiles)
        {
            foreach (Item item in inventory.items)
            {
                (item as Weapon)?.ItemUpdateLogic(sprite.pos.X, sprite.pos.Y);
            }
            bounds.BoundsToTexturePos(sprite.pos.X, sprite.pos.Y);
            Move(tiles);
        }
    }
}