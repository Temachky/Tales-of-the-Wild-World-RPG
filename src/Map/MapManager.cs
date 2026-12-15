using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using Newtonsoft.Json;

namespace Rog
{
    public class MapManager
    {
        public void GenerateAndWriteMap()
        {
            int[,] map =  new int[,]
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
            string JsonMap = JsonConvert.SerializeObject(map);

            using (StreamWriter writer = new StreamWriter("Map.json", false))
            {
                writer.Write(JsonMap);
            }
        }
        public int[,] ReadMap()
        {
            int[,] map;
            using (StreamReader reader = new StreamReader("Map.json"))
            {
                string JsonMap = reader.ReadLine();
                map = JsonConvert.DeserializeObject<int[,]>(JsonMap);  
            }
            return map;
        }

        public List<Entity> RegistryEntitiesInGame(params Entity[] entities)
        {
            List<Entity> entitie = new List<Entity>();
            foreach(Entity entity in entities)
            {
                entitie.Add(entity);
            }
            return entitie;
        }

        public Player InitializePlayer(string name)
        {
            return new Player(new EntitySprite(Global.Content.Load<Texture2D>("box"), new RectangleF(0, 0, 100, 100), new Vector2(0, 0)), new Health(10), new Bounds(100, 100), new Inventory(new Item[5]), name);
        }

        public Enemy InivializeEnemy(string name)
        {
            return new Enemy(new EntitySprite(Global.Content.Load<Texture2D>("box"), new RectangleF(50, 50, 100, 100), new Vector2(0, 0)), new Health(10), new Bounds(100, 100), new Inventory(new Item[5]), name);
        }
    }
}