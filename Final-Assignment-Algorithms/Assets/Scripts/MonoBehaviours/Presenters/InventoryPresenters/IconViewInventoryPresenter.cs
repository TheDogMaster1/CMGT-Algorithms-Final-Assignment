using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CMGTSA.Inventory
{
    // This class presents items of an inventory in a ListView format.
    public class IconViewInventoryPresenter : InventoryPresenter
    {
        // Indicates whether this inventory belongs to the player
        [SerializeField]
        private bool belongsToPlayer = true;
        [SerializeField]
        private InventoryType inventoryType;

        // Prefab used to display each item in the inventory list.
        [SerializeField]
        private ItemPresenter itemPresenterPrefab;

        // Parent transform under which item UI elements will be instantiated.
        public Transform listParent;

        // UI text element that displays the name of the current sorting strategy.
        [SerializeField]
        private TextMeshProUGUI sortingStrategyNameText;

        private void OnEnable()
        {
            // If the inventory belongs to the player, get it from the player inventory controller singleton.
            if (belongsToPlayer && inventoryType == InventoryType.consumable)
                inventory = SingletonPlayerInventoryController.Instance.consumableInventory;
            else if (belongsToPlayer && inventoryType == InventoryType.equipment)
                inventory = SingletonPlayerInventoryController.Instance.equipmentInventory;
            //PresentInventory();
        }

        // Populates the inventory list UI with sorted items.
        public override void PresentInventory()
        {
            // Clear any existing item UI elements.
            ClearList();

            // Get sorted items from the inventory.
            Item[] items = inventory.GetSortedItems();

            Dictionary<string, ItemPresenter> stackableItemDictionary = new();
            Dictionary<string, int> stackableItemAmmount = new();

            // Instantiate and present each item in the UI.
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].Stackable)
                {
                    if (!stackableItemDictionary.ContainsKey(items[i].ItemName) || stackableItemAmmount.ContainsKey(items[i].ItemName) && stackableItemAmmount[items[i].ItemName] == items[i].StackSize)
                    {

                        ItemPresenter itemPresenter = Instantiate<ItemPresenter>(itemPresenterPrefab);
                        itemPresenter.PresentItem(items[i]);

                        // Set the parent and scale for proper UI layout.
                        itemPresenter.transform.SetParent(listParent);
                        itemPresenter.transform.localScale = Vector3.one;
                        stackableItemDictionary[items[i].ItemName] = itemPresenter;
                        stackableItemAmmount[items[i].ItemName] = 1;
                    }
                    else
                    {
                        stackableItemDictionary[items[i].ItemName].PresentItem(items[i]);
                        stackableItemAmmount[items[i].ItemName] += 1;
                    }
                }
                else
                {
                    ItemPresenter itemPresenter = Instantiate<ItemPresenter>(itemPresenterPrefab);
                    itemPresenter.PresentItem(items[i]);

                    // Set the parent and scale for proper UI layout.
                    itemPresenter.transform.SetParent(listParent);
                    itemPresenter.transform.localScale = Vector3.one;
                }
            }

            // Update the sorting strategy text if the UI element is assigned.
            if (sortingStrategyNameText != null)
                sortingStrategyNameText.text = inventory.GetCurrentStrategyName();
        }

        // Clears all child item UI elements from the list except the parent itself.
        private void ClearList()
        {
            foreach (Transform transform in listParent.GetComponentsInChildren<Transform>())
            {
                if (transform != listParent)
                    Destroy(transform.gameObject);
            }
        }

        // Handles navigation input for changing the sorting strategy.
        public void Navigate(InputAction.CallbackContext context)
        {
            // Read directional input from the controller/keyboard.
            Vector2 moveVector = context.ReadValue<Vector2>();

            // Navigate to the previous sorting strategy if moving left.
            if (moveVector.x == -1)
            {
                RefreshInventoryWithPrevSorting();
            }

            // Navigate to the next sorting strategy if moving right.
            if (moveVector.x == 1)
            {
                RefreshInventoryWithNextSorting();
            }
        }
    }
}
