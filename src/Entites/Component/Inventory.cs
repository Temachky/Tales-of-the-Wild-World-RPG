using System.Collections.Generic;

namespace Rog
{
    public class Inventory
    {
        // инвентарь
        public List<Item> items = new List<Item>();
        
        public Inventory(Item[] items)
        {
            RegistryItems(items);
        }
        public void RegistryItems(Item[] items)
        {
            for(int i = 0; i < 5; i++)
            {
                this.items[i] = items[i];
            }
        }
    }
}