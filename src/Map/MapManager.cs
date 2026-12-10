using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Rog
{
    public static class MapManager
    {
        public static void GenerateAndWriteMap()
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
        public static int[,] ReadMap()
        {
            int[,] map;
            using (StreamReader reader = new StreamReader("Map.json"))
            {
                string JsonMap = reader.ReadLine();
                map = JsonConvert.DeserializeObject<int[,]>(JsonMap);  
            }
            return map;
        }

        public static List<Entity> RegistryEntitiesInGame(params Entity[] entities)
        {
            List<Entity> entitie = new List<Entity>();
            foreach(Entity entity in entities)
            {
                entitie.Add(entity);
            }
            return entitie;
        }
    }
}