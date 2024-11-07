using UnityEngine;
using UnityEngine.UI;

namespace SaturdaySimulator
{
    public interface IMenuService
    {
        public void OpenMenu();
        public void CloseMenu();
    }
    
    public class Menu : MonoBehaviour, IMenuService
    {
        [Header("UI")]
        [SerializeField] protected Selectable _firstSelected;

        protected Canvas _canvas;
        
        protected const int CloseDelayMilli = 10;
        protected const int OpenDelayMilli = 10;

        protected virtual void Initialize()
        {
            _canvas = GetComponentInChildren<Canvas>(true);
            _canvas.gameObject.SetActive(false);
        }
        
        public virtual void OpenMenu()
        {
            _canvas.gameObject.SetActive(true);
        }

        public virtual void CloseMenu()
        {
            _canvas.gameObject.SetActive(false);
        }
    }
}