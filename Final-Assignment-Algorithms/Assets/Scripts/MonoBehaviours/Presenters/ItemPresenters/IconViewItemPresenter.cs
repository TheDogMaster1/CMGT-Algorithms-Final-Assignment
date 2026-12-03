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
            switch (currentItem)
            {
                case ConsumableItem consumableItem:
                    if (consumableItem.Healing > 0) ItemInfoDisplayer.itemInfo += $"\nHealing: {consumableItem.Healing}";
                    break;
                case SwordItem SwordItem:
                    if (SwordItem.Attack > 0) ItemInfoDisplayer.itemInfo += "\nAttack: " + SwordItem.Attack;
                    break;
                case ArmorItem armorItem:
                    if (armorItem.Defense > 0) ItemInfoDisplayer.itemInfo += "\nDefense: " + armorItem.Defense;
                    break;
            }
        }
        public void ClearItemInfo()
        {
            ItemInfoDisplayer.itemInfo = "";
        }
    }
}
