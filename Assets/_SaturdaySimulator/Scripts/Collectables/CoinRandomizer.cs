using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SaturdaySimulator
{
    public class CoinRandomizer : MonoBehaviour
    {
        [SerializeField] private List<Item> _coins;

        [Header("Settings")]
        [SerializeField] private int _amountOfCoins = 3;

        private void Awake()
        {
            _coins = new List<Item>(transform.GetComponentsInChildren<Item>());

            foreach (var coin in _coins.ToList())
            {
                if (coin.Type != ItemType.Coin)
                    _coins.Remove(coin);
                else
                    coin.gameObject.SetActive(false);
            }
        }

        private void Start()
        {
            Randomize();
        }

        private void Randomize()
        {
            List<int> indexList = GenerateIntegerList(0, _coins.Count-1);
            ShuffleList(indexList);

            for (int i = 0; i < _amountOfCoins; i++)
            {
                _coins[indexList[i]].gameObject.SetActive(true);
            }
        }
        
        public List<int> GenerateIntegerList(int min, int max)
        {
            List < int > list = new List<int>();
            for (int i = min; i <= max; i++)
            {
                list.Add(i);
            }
            return list;
        }
        
        public List <int> ShuffleList(List <int> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                int temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
            return list;
        }
    }
}
