using System;
using System.Collections.Generic;
using System.Linq;
using Baka.Utilities;
using UnityEngine;

namespace SaturdaySimulator
{
    public class ClothingManager : MonoBehaviour
    {
        [SerializeField, ReadOnly] private List<Clothing> _clothes;

        private void Awake()
        {
            _clothes = new List<Clothing>(transform.GetComponentsInChildren<Clothing>());
        
            foreach (var clothing in _clothes.ToList())
            {
                clothing.gameObject.SetActive(false);
            }
        }

        private void Start()
        {
            Randomize();
        }

        private void Randomize()
        {
            var clothesLists = new List<List<Clothing>>();
            
            for (int i = 0; i < Enum.GetNames(typeof(Clothing.ClothingType)).Length; i++)
            {
                clothesLists.Add(new List<Clothing>());
                
                foreach (var clothing in _clothes)
                {
                    if ((int)clothing.CType != i)
                        continue;
                    
                    clothesLists[i].Add(clothing);
                }
                
                clothesLists[i].Shuffle();
                clothesLists[i][0].gameObject.SetActive(true);
            }
        }
    }
}
