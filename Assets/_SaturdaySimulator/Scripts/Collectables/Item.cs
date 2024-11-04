namespace SaturdaySimulator
{
    public class Item : Collectable
    {
        protected override void Collect(Inventory inventory)
        {
            // Adds this item to the inventory
            inventory.AddItem(_type);
        
            // Call and do base.Collect from Collectable.cs after this override
            base.Collect(inventory);
        }
    }
}