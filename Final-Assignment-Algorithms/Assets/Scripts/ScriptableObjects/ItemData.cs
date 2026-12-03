using System;
using UnityEngine;

namespace CMGTSA.Inventory
{
    /// <summary>
    /// This is the script for creating an ItemData scriptable object, which is
    /// "blueprint" to create item objects with the properties set up in the inspector,
    /// it is an implementation of factory pattern.defenseite
    /// </summary>
    public abstract class ItemData : ScriptableObject
    {
        [Header("Unique id for each item")]
        public string id;

        [Header("Core properties")]
        public string itemName;
        public bool stackable;
        [Min(1)]
        public int StackSize = 1;

        [Header("Visuals")]
        public Sprite itemIcon;
        public GameObject itemModel;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(id))
            {
                id = itemName + Guid.NewGuid().ToString();
            }
        }

        public abstract Item CreateItem();
    }

    [Serializable]
    public class Item
    {
        [Header("Unique id for each item")]
        [SerializeField]
        protected string id;
        public string Id => id;//This setup allows access to the private field 'id'
                               //while also allows it to be shown in the inspector

        [Header("Core properties")]
        [SerializeField]
        protected string itemName;
        public string ItemName => itemName;
        [SerializeField]
        protected bool stackable;
        public bool Stackable => stackable;
        [SerializeField]
        protected int stackSize;
        public int StackSize => stackSize;

        [Header("Visuals")]
        public Sprite itemIcon;
        public GameObject itemModel;
    }
}
