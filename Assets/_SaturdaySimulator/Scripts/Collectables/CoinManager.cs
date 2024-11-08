using System.Collections.Generic;
using System.Linq;
using Baka.Utilities;
using UnityEngine;

namespace SaturdaySimulator
{
    public class CoinManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int _amountOfCoins = 3;
        
        [SerializeField, ReadOnly] private List<Item> _coins;

        public static int MaxAmountOfCoins { get; private set; }

        private void Awake()
        {
            _coins = new List<Item>(transform.GetComponentsInChildren<Item>());

            foreach (var coin in _coins.ToList())
            {
                if (coin.Type != Item.ItemType.Coin)
                    _coins.Remove(coin);
                else
                    coin.gameObject.SetActive(false);
            }
        }

        private void Start()
        {
            Randomize();

            MaxAmountOfCoins = _amountOfCoins;
        }

        private void Randomize()
        {
            _coins.Shuffle();

            for (int i = 0; i < _amountOfCoins; i++)
            {
                _coins[i].gameObject.SetActive(true);
            }
        }
    }
}
