using System.Collections.Generic;
using System.Linq;
using CMGTSA.Inventory;


public class HighestDefenseSortingStrategy : ItemSortingStrategy
{
    public override Item[] GetSortedItems(List<Item> items)
    {
        List<ArmorItem> ArmorItems = new List<ArmorItem>();
        List<EquipmentItem> fullList = new List<EquipmentItem>();
        foreach (EquipmentItem equipmentItem in items)
        {
            switch (equipmentItem)
            {
                case ArmorItem armor:
                    ArmorItems.Add(armor);
                    break;
                case EquipmentItem:
                    fullList.Add(equipmentItem);
                    break;
            }
        }
        fullList.AddRange(ArmorItems.OrderByDescending(i => i.Defense).Reverse());
        return fullList.ToArray().Reverse().ToArray();
    }
}
    
