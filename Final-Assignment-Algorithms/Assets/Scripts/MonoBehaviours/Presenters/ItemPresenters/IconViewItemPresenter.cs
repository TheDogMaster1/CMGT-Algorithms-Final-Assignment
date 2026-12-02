using UnityEngine.UI;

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

        public void DisplayItemInfo()
        {
            //todo: display the item info by modifying ItemInfoDisplayer.itemInfo
            ItemInfoDisplayer.itemInfo = "Name: " + currentItem.ItemName;
            //if (currentItem.Attack > 0) ItemInfoDisplayer.itemInfo += "\nAttack: " + currentItem.Attack;
            //if (currentItem.Defense > 0) ItemInfoDisplayer.itemInfo += "\nDefense: " + currentItem.Defense;
        }

        public void ClearItemInfo()
        {
            ItemInfoDisplayer.itemInfo = "";
        }
    }
}
