using UnityEngine;

namespace SaturdaySimulator
{
    public class Clothing : Item
    {
        public enum ClothingType
        {
            Shirt,
            Pants,
            Cap,
            SockLeft,
            SockRight
        }

        [SerializeField] private ClothingType _clothingType;
        
        public ClothingType CType => _clothingType;

        // protected override void Collect(Inventory inventory)
        // {
        //     // Adds this item to the inventory
        //     inventory.AddItem(_type);
        //
        //     // Call and do base.Collect from Collectable.cs after this override
        //     base.Collect(inventory);
        // }
    }
}