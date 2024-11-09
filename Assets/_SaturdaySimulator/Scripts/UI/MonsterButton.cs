using TMPro;
using UnityEngine;

namespace SaturdaySimulator
{
    public class MonsterButton : MonoBehaviour
    {
        [SerializeField] private string _unknownText = "???";
        [SerializeField] private MonsterDataSO _monsterData;

        private TextMeshProUGUI _buttonLabel;

        private void Awake()
        {
            _buttonLabel = GetComponentInChildren<TextMeshProUGUI>();
        }

        private void Start()
        {
            if (_monsterData.Index == 0)
                return;
            
            if (PlayerSave.Monsters[_monsterData.Index-1] == 1)
            {
                _buttonLabel.SetText(_monsterData.MonsterName);
            }
            else
            {
                _buttonLabel.SetText(_unknownText);
            }
        }

        public void ShowCard()
        {
            if (_monsterData.Index == 0)
                CollectionMenu.Instance.ShowCard(_monsterData.MonsterSprite);
            else
                CollectionMenu.Instance.ShowCard(_monsterData.IsAvailable ? _monsterData.MonsterSprite : null);
        }
    }
}
