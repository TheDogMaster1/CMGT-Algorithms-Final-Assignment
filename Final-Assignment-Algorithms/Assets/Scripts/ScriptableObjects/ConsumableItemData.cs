using System;
using UnityEngine;
namespace CMGTSA.Inventory
{
    [CreateAssetMenu(fileName = "ConsumableItemData", menuName = "ItemData/ConsumableItemData")]
    public class ConsumableItemData : ItemData
    {
        [Header("Consumable item property")]
        public int healing;

        public override Item CreateItem()
        {
            return new ConsumableItem(this);
        }
    }

    [Serializable]
    public class ConsumableItem : Item
    {
        [Header("Consumable item property")]
        [SerializeField]
        private int healing;

        public int Healing => healing;
        public ConsumableItem(ConsumableItemData itemData)
        {
            id = itemData.id;
            itemName = itemData.itemName;
            stackable = itemData.stackable;
            stackSize = itemData.StackSize;

            itemIcon = itemData.itemIcon;
            itemModel = itemData.itemModel;

            healing = itemData.healing;
        }
    }
}
