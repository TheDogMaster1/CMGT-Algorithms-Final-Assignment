using System.Collections.Generic;
using System.Linq;

namespace CMGTSA.Inventory
{
    public class ZtoAItemSortStrategy : ItemSortingStrategy
    {
        public override Item[] GetSortedItems(List<Item> items)
        {
            Item[] sortedItems = items.OrderByDescending(i => i.ItemName).ToArray();
            return sortedItems;
        }
    }
}
