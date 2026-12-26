using UnityEngine.UI;
using UnityEngine;
using TMPro;

namespace CMGTSA.Inventory
{
    /// <summary>
    /// Todo: finish this class, then replace this header with your own class description.
    /// </summary>
    public class IconViewItemPresenter : ItemPresenter
    {
        public Image icon;
        public Item currentItem;
        public TMPNumberPresenter numberPresenter;

        public override void PresentItem(Item item)
        {
            icon.sprite = item.itemIcon;
            currentItem = item;
            numberPresenter.Number++;
            if (item.Stackable && numberPresenter.Number > 1 && numberPresenter.gameObject.activeSelf == false)
            {
                numberPresenter.gameObject.SetActive(true);
            }
        }

        public void EnableNumberPresenter()
        {
            numberPresenter.gameObject.SetActive(true);
        }

        public void OpenItemInfoDisplay()
        {
            displayInfo?.Invoke(currentItem);
           
        }
    }
}
