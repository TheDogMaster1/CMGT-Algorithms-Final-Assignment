using UnityEngine;
using TMPro;
using CMGTSA.Inventory;
using System;

/// <summary>
/// Display item info in GUI using a TextMeshProUGUI component.
/// </summary>
public class ItemInfoDisplayer : MonoBehaviour
{
    public static event Action<ConsumableItem> consumeItem;
    public static Action<EquipmentItem> equipItem;

    private Item currentItem;

    [SerializeField]
    private Transform infoDisplayer;
    [SerializeField]
    private TextMeshProUGUI itemInfoText;
    [SerializeField]
    private TextMeshProUGUI itemButtonText;

    private void DisplayInfo(Item item)
    {
        if (infoDisplayer == null)
        {
            Debug.Log("No info displayer was found");
            return;
        }
        infoDisplayer.gameObject.SetActive(true);
        currentItem = item;
        itemInfoText.text = "Name: " + item.ItemName;
        switch (item)
        {
            case ConsumableItem consumableItem:
                if (consumableItem.Healing > 0) itemInfoText.text += "\nHealing: " + consumableItem.Healing;
                itemButtonText.text = "Use";
                break;
            case SwordItem SwordItem:
                if (SwordItem.Attack > 0) itemInfoText.text += "\nAttack: " + SwordItem.Attack;
                itemButtonText.text = "Equip";
                break;
            case ArmorItem armorItem:
                if (armorItem.Defense > 0) itemInfoText.text += "\nDefense: " + armorItem.Defense;
                itemButtonText.text = "Equip";
                break;
        }
    }

    public void UseItem()
    {
        switch (currentItem)
        {
            case ConsumableItem consumableItem:
                if (consumableItem.Healing > 0)
                {
                    consumeItem?.Invoke(consumableItem);
                }
                break;
            case EquipmentItem equipmentItem:
                equipItem?.Invoke(equipmentItem);
                break;
        }
    }

    public void ClearItemInfo()
    {
        itemInfoText.text = "";
    }

    private void OnEnable()
    {
        ItemPresenter.displayInfo += DisplayInfo;
    }

    private void OnDisable()
    {
        ItemPresenter.displayInfo -= DisplayInfo;
    }
}
