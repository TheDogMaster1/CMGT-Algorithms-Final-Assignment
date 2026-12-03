using System;
using UnityEngine;
namespace CMGTSA.Inventory
{
    [CreateAssetMenu(fileName = "ArmorItemData", menuName = "ItemData/ArmorItemData")]
    public class ArmorItemData : EquipmentItemData
    {
        [Header("Equipment item property")]
        public int defense;

        public override Item CreateItem()
        {
            return new ArmorItem(this);
        }
    }

    [Serializable]
    public class ArmorItem : EquipmentItem
    {
        [SerializeField]
        private int defense;
        public int Defense => defense;

        public ArmorItem(ArmorItemData itemData)
        {
            id = itemData.id;
            itemName = itemData.itemName;
            stackable = itemData.stackable;
            stackSize = itemData.StackSize;

            itemIcon = itemData.itemIcon;
            itemModel = itemData.itemModel;

            defense = itemData.defense;
        }
    }
}
