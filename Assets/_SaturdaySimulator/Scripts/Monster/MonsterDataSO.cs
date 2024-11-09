using UnityEngine;

namespace SaturdaySimulator
{
    [CreateAssetMenu(fileName = "MonsterDataSO", menuName = "Scriptable Objects/MonsterDataSO")]
    public class MonsterDataSO : ScriptableObject
    {
        [SerializeField] public Sprite MonsterSprite;
        [SerializeField] public string MonsterName;
        [SerializeField] public int Index;
        [SerializeField] public int Rarity;
        
        public bool IsAvailable => PlayerSave.Monsters[Index-1] == 1;
    }
}
