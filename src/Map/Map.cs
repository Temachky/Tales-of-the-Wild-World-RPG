using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace Rog
{
    public class Map
    {
        public List<Entity> entities;
        public int[,] map;
        public Tile[,] tiles;
        public Player player;
        Enemy enemy;

        int row, column, x, y;

        public Map()
        {
            // генерируем карту и определяем какие тайлы будут на карте
            MapManager manager = new MapManager();
            manager.GenerateAndWriteMap();
            map = manager.ReadMap();
            tiles = WriteTilesArray();
            entities = manager.RegistryEntitiesInGame(manager.InitializePlayer("Grisha"), manager.InitializeEnemy("Cool"));
            player = entities[0] as Player;
            enemy = entities[1] as Enemy;

        }

        public Tile[,] WriteTilesArray()
        {
            Tile[,] tiles = new Tile[map.GetLength(0), map.GetLength(1)];
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    tiles[i, j] = new Tile(Global.Content.Load<Texture2D>(Global.DigitToNameTile[0]), new Rectangle(0, 0, 150, 75), Global.DigitToNameTile[0], new Rectangle(0, 0, 120, 25), new Vector2(i, j));
                }
            }
            return tiles;
        }

        public void MapUpdateLogic(int x, int y, Vector2 vector)
        {
            this.x = x;
            this.y = y;

            for (column = map.GetLength(1) - 1; column >= 0; column--)
            {
                for (row = 0; row < map.GetLength(0); row++)
                {
                    if (map[row, column] == 1)
                        tiles[row, column].IsVisible = true;

                    tiles[row, column].pos.X = this.x;
                    tiles[row, column].pos.Y = this.y;
                    tiles[row, column].BoundsCoorToTexture();
                    tiles[row, column].AnimateTileOnCLick(vector);

                    this.x += 75;
                    this.y += 25;
                }
                this.x -= (map.GetLength(0) + 1) * 75;
                this.y -= (map.GetLength(0) - 1) * 25;
            }
            player.AlwaysUpdate(tiles);
            enemy.AlwaysUpdate(tiles);

        }

        public void DrawMap()
        {
            for (column = map.GetLength(1) - 1; column >= 0; column--)
            {
                for (row = 0; row < map.GetLength(0); row++)
                {
                    if (map[row, column] == 1)
                    {
                        Rectangle rec = (Rectangle)tiles[row, column].pos;
                        rec.Y -= (int)MathF.Round(tiles[row, column].AnimationOffset);
                        Global._spriteBatch.Draw(tiles[row, column].texture, rec, Color.White);
                    }
                }
            }
        }

        public void AllDrawLogic()
        {
            DrawMap();
            foreach (Entity entity in entities)
            {
                entity.DrawEntity();
                entity.DrawInventory();
            }
        }
    }
}