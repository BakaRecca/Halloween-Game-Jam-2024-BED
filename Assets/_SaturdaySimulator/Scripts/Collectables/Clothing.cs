using UnityEngine;

namespace SaturdaySimulator
{
    [SelectionBase]
    public class Clothing : Item
    {
        public enum ClothingType
        {
            Shirt,
            Shorts,
            Cap,
            SockLeft,
            SockRight
        }

        [SerializeField] private ClothingType _clothingType;
        
        public ClothingType CType => _clothingType;

        protected override void Collect(Inventory inventory)
        {
            // Call and do base.Collect from Collectable.cs after this override
            base.Collect(inventory);
        }
    }
}