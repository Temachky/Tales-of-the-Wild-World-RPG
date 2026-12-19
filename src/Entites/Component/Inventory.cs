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
        public void RegistryItems(params Item[] items)
        {
            for (int i = 0; i < items.Length; i++)
            {
                this.items.Add(items[i]);
            }
        }
    }
}