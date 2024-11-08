using UnityEngine;

namespace SaturdaySimulator
{
    public class PlayerSave
    {
        public static int Coins;
        public static int BonusCoins;
        // public static int MaxLevelCoins;
        
        private const string CoinsKey = "Coins";

        public PlayerSave()
        {
            Load();
        }

        public static void Save()
        {
            PlayerPrefs.SetInt(CoinsKey, Coins);
            
            // Debug.Log($"Saved Player Save");
        }

        private static void Load()
        {
            Coins = PlayerPrefs.GetInt(CoinsKey, 0);
            
            // Debug.Log($"Loaded Player Save");
        }
    }
}