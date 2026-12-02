using UnityEngine;
using CMGTSA.Inventory;
using System;
using UnityEngine.InputSystem;

/// <summary>
/// Controls the chests in 2D scene, give an item when opened if the chest has
/// an ItemContainer component.
/// </summary>
public class Chest : MonoBehaviour
{
    [SerializeField]
    private DialoguePresenter getItemDialoguePresenter;
    [SerializeField]
    private bool readyToOpen = false;
    private bool opened = false;
    public GameObject openedVisual;
   

    public SpriteRenderer itemSprite;
    public Animator getItemAnimator;

    void Start()
    {
        openedVisual.SetActive(false);
        getItemAnimator.enabled = false;
    }

    private void OnEnable()
    {
        //PlayerControl.onInteract += Open;
    }

    private void OnDisable()
    {
        //PlayerControl.onInteract -= Open;
    }

    public void Open()
    {
        if (readyToOpen && !opened)
        {
            readyToOpen = false;
            opened = true;

            openedVisual.SetActive(true);
            ItemContainer itemContainer = GetComponent<ItemContainer>();
            if(itemContainer != null)
            {
                Item item = itemContainer.GiveItem();
                getItemDialoguePresenter.PresentDialogue("You've found " + item.ItemName + "!");
                getItemDialoguePresenter.gameObject.SetActive(true);
                itemSprite.sprite = item.itemIcon;
                getItemAnimator.enabled = true;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            readyToOpen = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            readyToOpen = false;
        }
    }
}
