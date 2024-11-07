using System;
using UnityEngine;

namespace SaturdaySimulator
{
    [SelectionBase]
    public class Item : Collectable
    {
        public static event Action<ItemType> Collected;
        
        public enum ItemType
        {
            Coin,
            Clothing
        }
        
        [SerializeField] private ItemType _type;         // Determinants which type of item this is
        
        public ItemType Type => _type;
        
        protected override void Collect(Inventory inventory)
        {
            // Adds this item to the inventory
            inventory.AddItem(_type);
        
            // Call and do base.Collect from Collectable.cs after this override
            base.Collect(inventory);
            
            Collected?.Invoke(_type);
        }
    }
}