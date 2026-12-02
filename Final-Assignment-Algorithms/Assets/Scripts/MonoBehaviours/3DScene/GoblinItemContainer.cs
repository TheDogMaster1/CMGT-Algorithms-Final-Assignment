using UnityEngine;
using CMGTSA.Inventory;

/// <summary>
/// An item container for the goblin shop.
/// </summary>
public class GoblinItemContainer : ItemContainer
{
    public void GetRobbed()
    {
        GiveItem();
    }
}
