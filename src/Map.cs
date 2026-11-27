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
        public Tile tileGrass;
        int row, column, x, y, HasTile;

        public Map()
        {
            // генерируем карту и определяем какие тайлы будут на карте
            tileGrass = new Tile(Global.Content.Load<Texture2D>(Global.DigitToNameTile[0]),new Rectangle(0,0,150,75),Global.DigitToNameTile[0], new Rectangle(120, 25, 120, 25));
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

        public void DrawMap(int x, int y)
        {
            this.x = x;
            this.y = y;
            column = map.GetLength(1) - 1;
            for(; column >= 0; column--)
            {
                row = 0;
                for(; row < map.GetLength(0); row++)
                {
                    HasTile = map[row, column];
                    if(HasTile == 1){
                    tiles[row, column].pos.X = this.x;
                    tiles[row, column].pos.Y = this.y;
                    Global._spriteBatch.Draw(tiles[row,column].texture, (Rectangle) tiles[row,column].pos, Color.White); 
                    tiles[row, column].BoundsCoorToTexture();
                    Global._spriteBatch.FillRectangle(tiles[row, column].bounds, Color.Red * 0.5f);
                    }

                    this.x += 75;
                    this.y += 25;
                }
                this.x -= (map.GetLength(0) + 1) * 75; 
                this.y -= (map.GetLength(0) - 1) * 25 ;
            }
        }

        public void MapUpdateLogic()
        {
            tileGrass.BoundsCoorToTexture();
        }
    }
}