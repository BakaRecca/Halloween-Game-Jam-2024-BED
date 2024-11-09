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

        private const int MaxMonsters = 8;

        private bool _AllUnlocked;

        public PlayerSave()
        {
            Monsters = new int[MaxMonsters];
            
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

        public static int GetRandomMonster()
        {
            // All available??

            int collected = 0;
            
            foreach (var monster in Monsters)
            {
                if (monster == 1)
                    collected++;
            }

            if (collected >= MaxMonsters)
                return Random.Range(0, Monsters.Length);;

            int random;
            
            do
            {
                random = Random.Range(0, Monsters.Length);
                // Debug.Log($"Random index???: {random}");
            } while (Monsters[random] == 1);
            
            // Debug.Log($"Random monster: {random}");
            
            Monsters[random] = 1;
            
            return random;
        }

        private static void Load()
        {
            Coins = PlayerPrefs.GetInt(CoinsKey, 0);

            for (int i = 0; i < Monsters.Length; i++)
            {
                Monsters[i] = PlayerPrefs.GetInt(MonsterKey + i, 0);
                // Debug.Log($"Monster[{i}]: {Monsters[i]}");
            }
            
            // Debug.Log($"Loaded Player Save");
        }

        public static void UnlockAll()
        {
            // foreach (var monster in Monsters)
            // {
                for (int i = 0; i < Monsters.Length; i++)
                {
                    Monsters[i] = 1;
                }
            // }
        }

        public static void LockAll()
        {
            for (int i = 0; i < Monsters.Length; i++)
            {
                Monsters[i] = 0;
            }
        }

        public static void TEST()
        {
            UnlockAll();
            Monsters[0] = 0;
        }
    }
}