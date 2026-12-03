using System.Collections.Generic;
using System.Linq;

namespace CMGTSA.Inventory
{
    public class HighestHealingSortingStrategy : ItemSortingStrategy
    {
        public override Item[] GetSortedItems(List<Item> items)
        {
            List<ConsumableItem> sortedItems = new();
            foreach (ConsumableItem item in items)
            {
                sortedItems.Add(item);
            }
            return sortedItems.OrderByDescending(i => i.Healing).ToArray();
        }
    }
}
