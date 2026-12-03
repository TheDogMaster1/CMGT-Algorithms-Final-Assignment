using CMGTSA.Inventory;
using System.Collections.Generic;
using System.Linq;

public class LowestHealingSortingStrategy : ItemSortingStrategy
{
    public override Item[] GetSortedItems(List<Item> items)
    {
        List<ConsumableItem> sortedItems = new();
        foreach (ConsumableItem item in items)
        {
            sortedItems.Add(item);
        }
        return sortedItems.OrderByDescending(i => i.Healing).Reverse().ToArray();
    }
}
