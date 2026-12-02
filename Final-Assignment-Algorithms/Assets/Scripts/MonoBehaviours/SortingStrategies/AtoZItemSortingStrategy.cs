using System.Collections.Generic;
using System.Linq;

namespace CMGTSA.Inventory
{
    public class AtoZItemSortingStrategy : ItemSortingStrategy
    {
        public override Item[] GetSortedItems(List<Item> items)
        {
            Item[] sortedItems = items.OrderBy(i => i.ItemName).ToArray();
            return sortedItems;
        }
    }
}
