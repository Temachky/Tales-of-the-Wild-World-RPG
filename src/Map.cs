using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using Newtonsoft.Json;

namespace Rog
{
    public class Map
    {        
        public int[,] map;
        string JsonMap;
        Tile tileGrass;
        int row, column, HasTile;

        public Map()
        {
            // генерируем карту и определяем какие тайлы будут на карте
            tileGrass = new Tile(Global.Content.Load<Texture2D>(Global.DigitToNameTile[0]),new Rectangle(0,0,150,75),Global.DigitToNameTile[0], new Rectangle(145, 25, 0, 0));
            map = GenerateMap();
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
        }

        public void DrawMap(int x, int y)
        {
            tileGrass.pos.X = x;
            tileGrass.pos.Y = y;
            column = map.GetLength(1) - 1;
            for(; column >= 0; column--)
            {
                row = 0;
                for(; row < map.GetLength(0); row++)
                {
                    HasTile = map[row, column];
                    if(HasTile == 1)
                    Global._spriteBatch.Draw(tileGrass.texture, (Rectangle)tileGrass.pos, Color.White);

                    tileGrass.pos.X += 75;
                    tileGrass.pos.Y += 25;
                }
                tileGrass.pos.X -= (map.GetLength(0) + 1) * 75; 
                tileGrass.pos.Y -= (map.GetLength(0) - 1) * 25 ;
            }
        }

        public void MapUpdateLogic()
        {
            tileGrass.BoundsCoorToTexture();
        }
    }
}