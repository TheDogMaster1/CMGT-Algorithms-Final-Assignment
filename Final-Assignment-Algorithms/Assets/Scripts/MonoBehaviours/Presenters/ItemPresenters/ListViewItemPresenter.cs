using TMPro;
using UnityEngine.UI;

namespace CMGTSA.Inventory
{
    /// <summary>
    /// This class presents an item in a list in the GUI.
    /// </summary>
    public class ListViewItemPresenter : ItemPresenter
    {
        public Image icon;
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI attackText;
        public TextMeshProUGUI defenseText;
        public TMPNumberPresenter numberPresenter;

        public override void PresentItem(Item item)
        {
            icon.sprite = item.itemIcon;
            nameText.text = item.ItemName;
            //if (item.Attack != 0)
            //    attackText.text = item.Attack.ToString();
            //else
            //    attackText.text = "";
            //if (item.Defense != 0)
            //    defenseText.text = item.Defense.ToString();
            //else
            //    defenseText.text = "";
            numberPresenter.Number++;
            if (item.Stackable && numberPresenter.Number > 1 && numberPresenter.gameObject.activeSelf == false)
            {
                numberPresenter.gameObject.SetActive(true);
            }
        }
    }
}
