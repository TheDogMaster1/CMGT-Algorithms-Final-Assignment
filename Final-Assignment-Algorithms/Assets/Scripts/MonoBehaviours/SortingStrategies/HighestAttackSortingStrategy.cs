using CMGTSA.Inventory;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HighestAttackSortingStrategy : ItemSortingStrategy
{
    public override Item[] GetSortedItems(List<Item> items)
    {
        List<SwordItem> swordItems = new List<SwordItem>();
        List<EquipmentItem> fullList = new List<EquipmentItem>();
        foreach (EquipmentItem equipmentItem in items)
        {
            switch (equipmentItem)
            {
                case SwordItem sword:
                    swordItems.Add(sword);
                    break;
                case EquipmentItem:
                    fullList.Add(equipmentItem);
                    break;
            }
        }
        fullList.AddRange(swordItems.OrderByDescending(i => i.Attack).Reverse());
        return fullList.ToArray().Reverse().ToArray();
    }
}
