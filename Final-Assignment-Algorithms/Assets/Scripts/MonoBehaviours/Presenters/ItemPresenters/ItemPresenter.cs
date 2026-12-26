using System;
using UnityEngine;

namespace CMGTSA.Inventory {

    /// <summary>
    /// Abstract item presenter, an item presenter presents an item as different
    /// visuals in the game.
    /// </summary>
    public abstract class ItemPresenter : MonoBehaviour
    {
        public static Action<Item> displayInfo;
        public abstract void PresentItem(Item item);
    }
}
