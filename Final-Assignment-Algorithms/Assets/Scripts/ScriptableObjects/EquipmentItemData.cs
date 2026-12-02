using System;
using UnityEngine;
namespace CMGTSA.Inventory
{
    [CreateAssetMenu(fileName = "EquipmentItemData", menuName = "ItemData/EquipmentItemData")]
    public class EquipmentItemData : ItemData
    {
        [Header("Equipment item property")]
        public int attack;

        public int defense;

        public override Item CreateItem()
        {
            return new EquipmentItem(this);
        }
    }

    [Serializable]
    public class EquipmentItem : Item
    {
        [SerializeField]
        private int attack;
        public int Attack => attack;

        [SerializeField]
        private int defense;
        public int Defense => defense;

        public EquipmentItem(EquipmentItemData itemData)
        {
            id = itemData.id;
            itemName = itemData.itemName;
            stackable = itemData.stackable;
            stackSize = itemData.StackSize;

            itemIcon = itemData.itemIcon;
            itemModel = itemData.itemModel;

            attack = itemData.attack;
            defense = itemData.defense;
        }
    }
}
