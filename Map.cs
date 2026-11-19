using System.IO;
using Newtonsoft.Json;

namespace Rog
{
    public class Map
    {        
        int[,] map;

        public Map()
        {

            map = GenerateMap();
        }


        public int[,] GenerateMap()
        {
            map = new int[,]
            {
                {0,1,1,1,1,1,0},
                {1,0,0,1,1,1,0},
                {1,1,1,1,1,1,0}
            };
            
            string JsonMap = JsonConvert.SerializeObject(map);

            using (StreamWriter writer = new StreamWriter("Map.json", false))
            {
                writer.Write(JsonMap);
            }
            return map;
        }
    }
}