using System;
using System.IO;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using Newtonsoft.Json;

namespace Rog
{
    public class Map
    {        
        public int[,] map;
        public Tile[,] tiles;
        string JsonMap;
        int row, column, x, y;

        public Map()
        {
            // генерируем карту и определяем какие тайлы будут на карте
            map = GenerateMap();
            tiles = new Tile[map.GetLength(0), map.GetLength(1)];
        }

        public int[,] GenerateMap()
        {
            map = new int[,]
            {
                {0,1,1,1,1,0,0,0,0,1,0,0,0,1,0,0,1,0,0,1,1,1},
                {0,1,0,0,0,0,0,0,1,0,1,0,0,1,0,0,1,0,1,0,0,1},
                {0,1,0,0,0,0,0,0,1,0,1,0,0,1,0,0,1,0,0,1,1,1},
                {0,1,0,0,0,0,0,0,1,1,1,0,0,1,1,1,1,0,0,0,1,1},
                {0,1,0,0,0,0,0,1,0,0,0,1,0,1,0,0,1,0,0,1,0,1},
                {0,1,1,1,1,0,0,1,0,0,0,1,0,1,0,0,1,0,1,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,1,1,1,0,1,1,1,0,0,1,1,0,0,0,0,0,0,0,0,0},
                {0,0,1,0,0,0,1,0,0,0,1,0,0,1,0,0,0,0,0,0,0,0},
                {0,0,1,0,0,0,1,1,1,0,1,0,1,1,0,0,0,0,0,0,0,0},
                {0,0,1,0,0,0,1,0,0,0,1,1,0,1,0,0,0,0,0,0,0,0},
                {0,0,1,0,0,0,1,1,1,0,1,0,0,1,0,0,0,0,0,0,0,0}
            };
            
            JsonMap = JsonConvert.SerializeObject(map);

            using (StreamWriter writer = new StreamWriter("Map.json", false))
            {
                writer.Write(JsonMap);
            }
            return map;
        }

        public void ReadMap()
        {
            using (StreamReader reader = new StreamReader("Map.json"))
            {
                JsonMap = reader.ReadLine();
                map = JsonConvert.DeserializeObject<int[,]>(JsonMap);  
            }
            for(int i = 0; i < map.GetLength(0); i++)
            {
                for(int j = 0; j < map.GetLength(1); j++)
                {
                    tiles[i, j] = new Tile(Global.Content.Load<Texture2D>(Global.DigitToNameTile[0]),new Rectangle(0,0,150,75),Global.DigitToNameTile[0], new Rectangle(0, 0, 120, 25));
                }
            }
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
    }
}