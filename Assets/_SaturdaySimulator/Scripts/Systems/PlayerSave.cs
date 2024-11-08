using UnityEngine;

namespace SaturdaySimulator
{
    public class PlayerSave
    {
        public static int Coins;
        public static int BonusCoins;
        // public static int MaxLevelCoins;
        public static int[] Monsters;
        
        private const string CoinsKey = "Coins";
        
        private static readonly string MonsterKey = "Monster";

        public PlayerSave()
        {
            Monsters = new int[8];
            
            Load();
        }

        public static void Save()
        {
            PlayerPrefs.SetInt(CoinsKey, Coins);
            
            for (int i = 0; i < Monsters.Length; i++)
            {
                PlayerPrefs.SetInt(MonsterKey + i, Monsters[i]);
            }
            
            // Debug.Log($"Saved Player Save");
        }

        public static void GetRandomMonster()
        {
            int random = Random.Range(0, Monsters.Length-1);
            
            Monsters[random] = 1;
        }

        private static void Load()
        {
            Coins = PlayerPrefs.GetInt(CoinsKey, 0);

            for (int i = 0; i < Monsters.Length; i++)
            {
                Monsters[i] = PlayerPrefs.GetInt(MonsterKey + i, 0);
            }
            
            // Debug.Log($"Loaded Player Save");
        }
    }
}