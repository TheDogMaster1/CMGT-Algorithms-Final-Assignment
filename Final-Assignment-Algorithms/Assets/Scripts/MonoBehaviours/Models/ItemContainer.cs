using System;
using UnityEngine;

namespace CMGTSA.Inventory
{
    /// <summary>
    /// An item container that invoke the onGetItem action to
    /// give an item, basicevent bus pattern implemention, which
    /// will be introduced in bootcamp 3.
    /// </summary>
    public class ItemContainer : MonoBehaviour
    {
        public static Action<Item> onGetConsumableItem;
        public static Action<Item> onGetEquipmentItem;
        [SerializeField]
        private ItemData itemData;
        [SerializeField]
        private InventoryType itemType;

        public Item GiveItem()
        {
            Item item = itemData.CreateItem();
            if (itemType == InventoryType.consumable)
            {
                onGetConsumableItem?.Invoke(item);
            }
            else
            {
                onGetEquipmentItem?.Invoke(item);
            }
            return item;
        }

        public Item ReturnItem()
        {
            return itemData.CreateItem();
        }
    }
}
