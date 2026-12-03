using System;
using UnityEngine;
namespace CMGTSA.Inventory
{
    [CreateAssetMenu(fileName = "SwordItemData", menuName = "ItemData/SwordItemData")]
    public class SwordItemData : EquipmentItemData
    {
        [Header("Equipment item property")]
        public int attack;

        public override Item CreateItem()
        {
            return new SwordItem(this);
        }
    }

    [Serializable]
    public class SwordItem : EquipmentItem
    {
        [SerializeField]
        private int attack;
        public int Attack => attack;

        public SwordItem(SwordItemData itemData)
        {
            id = itemData.id;
            itemName = itemData.itemName;
            stackable = itemData.stackable;
            stackSize = itemData.StackSize;

            itemIcon = itemData.itemIcon;
            itemModel = itemData.itemModel;

            attack = itemData.attack;
        }
    }
}
