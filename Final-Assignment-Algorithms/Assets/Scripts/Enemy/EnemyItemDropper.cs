using CMGTSA.Inventory;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Inventory))]
public class EnemyItemDropper : MonoBehaviour
{
    [SerializeField]
    private Inventory inventory;

    [SerializeField]
    private GameObject itemObjectPrefab;

    private void Start()
    {
        inventory = GetComponent<Inventory>();
    }

    private void DropItems(EnemyDieEvent enemyDieEvent)
    {
        Enemy enemy = enemyDieEvent.enemy;
        int dropAmount = Random.Range(enemy.MinItemDropAmount, enemy.MaxItemDropAmount);
        for (int i = 0; i < dropAmount; i++)
        {
            List<Item> itemList = inventory.GetItems();
            if (itemList.Count == 0)
            {
                Debug.Log("Enemy has no items");
                return;
            }
            int itemInt = Random.Range(0, itemList.Count - 1);
            ItemObject itemObject = Instantiate(itemObjectPrefab, transform.position, Quaternion.identity).GetComponent<ItemObject>();
            //+new Vector3(Random.Range(-1, 1), Random.Range(-1, 1))
            itemObject.Init(itemList[itemInt]);
            inventory.RemoveItem(itemList[itemInt]);
        }
    }

    private void OnEnable()
    {
        EventBus<EnemyDieEvent>.OnEventPublished += DropItems;
    }

    private void OnDisable()
    {
        EventBus<EnemyDieEvent>.OnEventPublished -= DropItems;
    }
}
