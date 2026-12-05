using CMGTSA.Inventory;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ItemObject : MonoBehaviour
{
    public static Action<Item> onGetConsumableItem;
    public static Action<Item> onGetEquipmentItem;

    public ItemData itemData; //for testing, delete later.

    private Item item;

    [SerializeField]
    private SpriteRenderer itemSprite;

    [SerializeField]
    private float magnetSpeed;

    [SerializeField, Min(.001f)]
    private float scatterSpeed;

    [SerializeField]
    private float scatterDistance;

    //private void Start()
    //{
    //    Init(itemData.CreateItem());
    //}

    public void Init(Item pItem)
    {
        item = pItem;
        itemSprite.sprite = item.itemIcon;
    }

    private IEnumerator MagnetItem(Transform playerTransform)
    {
        while (Vector2.Distance(playerTransform.position, transform.position) > 0.1f)
        {
            Vector2 moveVector = (playerTransform.position - transform.position).normalized;
            transform.Translate(moveVector * magnetSpeed * Time.deltaTime);
            yield return null;
        }
        CollectItem();
    }

    private void CollectItem()
    {
        switch (item)
        {
            case ConsumableItem:
                onGetConsumableItem?.Invoke(item); 
                break;
            case EquipmentItem:
                onGetEquipmentItem?.Invoke(item);
                break;
        }
        Destroy(gameObject);
    }

    private IEnumerator Scatter(Transform otherItemTransform)
    {
        Debug.Log("Scattering");
        while(Vector2.Distance(otherItemTransform.position, transform.position) < scatterDistance)
        {
            Vector2 moveVector = (transform.position - otherItemTransform.position).normalized;
            if (otherItemTransform.position == transform.position)
            {
                moveVector.x = Random.Range(-1, 1);
                moveVector.y = Random.Range(-1, 1);
            }
            transform.Translate(moveVector * scatterSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           StartCoroutine(MagnetItem(collision.transform));
        }
        if (collision.gameObject.CompareTag("Item"))
        {
            StartCoroutine(Scatter(collision.transform));
        }
    }
}
