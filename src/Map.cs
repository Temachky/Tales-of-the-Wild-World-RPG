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
        Sprite tile;
        int row, column, x, y, HasTile;

        public Map()
        {
            tile = new Sprite(Global.Content.Load<Texture2D>("grass_tile"), new RectangleF(0,0,150,75));
            map = GenerateMap();
        }

        public int[,] GenerateMap()
        {
            map = new int[,]
            {
                {1,1,1,1,1,1},
                {1,1,1,1,1,1},
                {1,1,1,1,1,1},
                {1,1,1,1,1,1},
                {1,1,1,1,1,1},
                {1,1,1,1,1,1}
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
            this.x = x;
            this.y = y;
            column = map.GetLength(1) - 1;
            for(; column >= 0; column--)
            {
                row = 0;
                for(; row < map.GetLength(0); row++)
                {
                    HasTile = map[row, column];
                    if(HasTile == 1)
                    Global._spriteBatch.Draw(tile.texture, new Rectangle(x, y, (int)tile.pos.Width, (int)tile.pos.Height), Color.White);

                    x += 75;
                    y += 25;
                }
                x -= map.GetLength(0) * 75 + 75; 
                y -= (map.GetLength(1) - 1) * 25 ;
            }
        }
    }
}