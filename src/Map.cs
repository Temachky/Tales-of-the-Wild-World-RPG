using System.IO;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using Newtonsoft.Json;

namespace Rog
{
    public class Map
    {        
        int[,] map;
        string JsonMap;
        Sprite tile;

        public Map()
        {
            map = GenerateMap();
        }
        public void LoadGrassT()
        {
            tile = new Sprite(Global.Content.Load<Texture2D>("grass_tile"), new RectangleF(0,0,150,75)); 
        }

        public int[,] GenerateMap()
        {
            map = new int[,]
            {
                {0,1,1,1,1,1,0},
                {1,0,0,1,1,1,0},
                {1,1,1,1,1,1,0}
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

        public void DrawMap(SpriteBatch _spriteBatch, int x, int y)
        {
            foreach(int currentTile in map)
            {
              
            }
        }
    }
}