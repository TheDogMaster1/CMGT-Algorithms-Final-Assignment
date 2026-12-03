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

    private void OnEnable()
    {
        if (consumableInventory == null)
        {
            consumableInventory = transform.GetChild(0).GetComponent<Inventory>();
            Debug.Log($"Got component from: {transform.GetChild(0).name}");
            Debug.Log($"consumable inventory is {consumableInventory.ToString()}");
        }
        if (equipmentInventory == null)
        {
            equipmentInventory = transform.GetChild(1).GetComponent<Inventory>();
            Debug.Log($"Got component from: {transform.GetChild(1).name}");
        }
        if (consumableInventory != null)
        {
            ItemContainer.onGetConsumableItem += consumableInventory.AddItem;
        }
        if (equipmentInventory != null)
        {
            ItemContainer.onGetEquipmentItem += equipmentInventory.AddItem;
        }
    }

    private void OnDisable()
    {
        if (consumableInventory != null)
        {
            ItemContainer.onGetConsumableItem -= consumableInventory.AddItem;
        }
        if (equipmentInventory != null)
        {
            ItemContainer.onGetEquipmentItem -= equipmentInventory.AddItem;
        }
    }
}
