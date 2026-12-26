using CMGTSA.Inventory;
using UnityEngine;

/// <summary>
/// A singleton player inventory controller, it ensures that player's inventory
/// is shared in different scenes.
/// </summary>
public class SingletonPlayerInventoryController : MonoBehaviour
{
    public Inventory consumableInventory { get; private set; }
    public Inventory equipmentInventory { get; private set; }
    public static SingletonPlayerInventoryController Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddConsumableItem(Item item)
    {
        consumableInventory.AddItem(item);
    }

    public void RemoveConsumableItem(Item item)
    {
        consumableInventory.RemoveItem(item);
    }

    public void AddEquipmentItem(Item item)
    {
        equipmentInventory.AddItem(item);
    }

    public void RemoveEquipmentItem(Item item)
    {
        equipmentInventory.RemoveItem(item);
    }

    private void OnEnable()
    {
        if (consumableInventory == null)
        {
            consumableInventory = transform.GetChild(0).GetComponent<Inventory>();
        }
        if (equipmentInventory == null)
        {
            equipmentInventory = transform.GetChild(1).GetComponent<Inventory>();
        }
        if (consumableInventory != null)
        {
            ItemContainer.onGetConsumableItem += consumableInventory.AddItem;
            ItemObject.onGetConsumableItem += consumableInventory.AddItem;
        }
        if (equipmentInventory != null)
        {
            ItemContainer.onGetEquipmentItem += equipmentInventory.AddItem;
            ItemObject.onGetEquipmentItem += equipmentInventory.AddItem;
        }
    }

    private void OnDisable()
    {
        if (consumableInventory != null)
        {
            ItemContainer.onGetConsumableItem -= consumableInventory.AddItem;
            ItemObject.onGetConsumableItem -= consumableInventory.AddItem;
        }
        if (equipmentInventory != null)
        {
            ItemContainer.onGetEquipmentItem -= equipmentInventory.AddItem;
            ItemObject.onGetEquipmentItem -= equipmentInventory.AddItem;
        }
    }
}
