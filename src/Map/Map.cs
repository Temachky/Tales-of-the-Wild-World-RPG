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

        int row, column, x, y;

        public Map()
        {
            // генерируем карту и определяем какие тайлы будут на карте
            MapManager manager = new MapManager();
            manager.GenerateAndWriteMap();
            entities = manager.RegistryEntitiesInGame(new Player(new EntitySprite(Global.Content.Load<Texture2D>("box"), new RectangleF(0, 0, 100, 100), new Vector2(0, 0)), new Health(10), new Bounds(100, 100), new Inventory(new Item[5]), "Grisha"));
            map = manager.ReadMap();
            tiles = WriteTilesArray();
        }

        public Tile[,] WriteTilesArray()
        {
            Tile[,] tiles = new Tile[map.GetLength(0), map.GetLength(1)];
            for(int i = 0; i < map.GetLength(0); i++)
            {
                for(int j = 0; j < map.GetLength(1); j++)
                {
                    tiles[i, j] = new Tile(Global.Content.Load<Texture2D>(Global.DigitToNameTile[0]),new Rectangle(0,0,150,75),Global.DigitToNameTile[0], new Rectangle(0, 0, 120, 25), new Vector2(i, j));
                }
            }
            return tiles;
        }

        public void MapUpdateLogic(int x, int y, Vector2 vector)
        {
            this.x = x;
            this.y = y;
            
            for(column = map.GetLength(1) - 1; column >= 0; column--)
            {
                for(row = 0; row < map.GetLength(0); row++)
                {
                    if(map[row, column] == 1)
                    {
                    tiles[row, column].pos.X = this.x;
                    tiles[row, column].pos.Y = this.y;
                    tiles[row, column].BoundsCoorToTexture();
                    tiles[row, column].AnimateTileOnCLick(vector);
                    }

                    this.x += 75;
                    this.y += 25;
                }
                this.x -= (map.GetLength(0) + 1) * 75; 
                this.y -= (map.GetLength(0) - 1) * 25 ;
            }
        }

        public void DrawMap()
        {
            for(column = map.GetLength(1) - 1; column >= 0; column--)
            {
                for(row = 0; row < map.GetLength(0); row++)
                {
                    if(map[row, column] == 1)
                    {
                    Rectangle rec = (Rectangle) tiles[row, column].pos;
                    rec.Y -= (int) MathF.Round(tiles[row, column].AnimationOffset);
                    Global._spriteBatch.Draw(tiles[row,column].texture, rec, Color.White);
                    }
                }
            }
        }

        public void AllDrawLogic()
        {
            DrawMap();
            foreach(Entity entity in entities)
            {
                entity.DrawEntity();
            }
        }
    }
}           