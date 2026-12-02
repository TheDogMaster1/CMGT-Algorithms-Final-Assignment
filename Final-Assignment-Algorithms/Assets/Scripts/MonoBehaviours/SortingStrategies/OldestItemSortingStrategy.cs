using System.Collections.Generic;

namespace CMGTSA.Inventory
{
    /// <summary>
    /// This is a dummy strategy class, it just convert the item list to an array
    /// and return it without any sorting.
    /// </summary>
    public class OldestItemSortingStrategy : ItemSortingStrategy
    {
        public override Item[] GetSortedItems(List<Item> items)
        {
            Item[] sortedItems = items.ToArray();
            return sortedItems;
        }
    }
}
