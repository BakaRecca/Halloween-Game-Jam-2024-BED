using Baka.Utilities;
using UnityEngine;

namespace SaturdaySimulator
{
    public class GetDressed : MonoBehaviour
    {
        [SerializeField, ReadOnly] private int _coinsCollected;
        [SerializeField, ReadOnly] private int _clothesCollected;
        
        [SerializeField] private int _clothesToBeCollected = 5;

        private void Start()
        {
            Item.Collected += ItemOnCollected;
            
            Debug.Log($"Coins collected: {_coinsCollected}, Bonus: {PlayerSave.BonusCoins}, Total: {PlayerSave.Coins}");
        }

        private void OnDestroy()
        {
            Item.Collected -= ItemOnCollected;
        }

        private void ItemOnCollected(Item.ItemType itemType)
        {
            if (itemType == Item.ItemType.Coin)
                _coinsCollected++;
            else if (itemType == Item.ItemType.Clothing)
            {
                _clothesCollected++;
                CheckWinConditions();
            }
        }

        private void CheckWinConditions()
        {
            if (_clothesCollected < _clothesToBeCollected)
                return;

            PlayerSave.BonusCoins = _coinsCollected;
            
            Locator.Game.ChangeState(GameManager.GameState.Result);
        }
    }
}