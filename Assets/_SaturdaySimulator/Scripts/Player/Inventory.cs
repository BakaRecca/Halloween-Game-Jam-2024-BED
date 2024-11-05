// using System.Collections.Generic;

using System.Collections.Generic;
using UnityEngine;

namespace SaturdaySimulator
{
    public class Inventory : MonoBehaviour
    {
        private Dictionary<Item.ItemType, int> _items;       // This keeps track of all our current holding items

        private void Awake()
        {
            // Initializes our items
            _items = new Dictionary<Item.ItemType, int>();
        }

        public void AddItem(Item.ItemType type)
        {
            // If we already have the collected item type, increment it by one.
            // Otherwise, add this new item type ot our items
            if (!_items.TryAdd(type, 1))
                _items[type]++;
            // if (_items.ContainsKey(type))
            //     _items[type]++;
            // else
            //     _items.Add(type, 1);
        
            // if (type == ItemType.Crystal)
            //     HUDController.Instance.UpdateCrystals(_items[type]);// + 98);

            // if (type == ItemType.Crystal)
            //     HUDController.Instance.UpdateScore(_items[type]);// + 198);
        
            // if (type == ItemType.KeyRed)
            //     HUDController.Instance.UpdateKeys(_items[type]);// + 8);
        
            // if (type == ItemType.Crystal)
            //     HUDController.Instance.UpdateTime(_items[type]);// + 58.69f);
            
            // Print();
        }

        public bool TryUseItem(Item.ItemType type)
        {
            // If we don't have the requested item we can't use it
            if (!HasItem(type))
                return false;

            // Remove one from our inventory
            _items[type]--;

            // If it's the last one, remove the entry entirely from our inventory
            if (_items[type] <= 0)
                _items.Remove(type);
        
            // We used the item
            return true;
        }

        private bool HasItem(Item.ItemType type)
        {
            // Checks if we have the item type and more than 0 amount of it
            return _items.ContainsKey(type) && _items[type] > 0;
        }

        private void Print()
        {
            string msg = "Inventory:\n";
            
            foreach (var item in _items)
            {
                msg += $"Item: {item.Key} - {item.Value}";
            }
            
            Debug.Log(msg);
        }
    }
}