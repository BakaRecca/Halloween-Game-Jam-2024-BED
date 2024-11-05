using SaturdaySimulator;
using UnityEngine;
using UnityEngine.InputSystem;

public class IntroController : MonoBehaviour
{
    [SerializeField] private InputActionReference _startActionRef;
    
    private InputAction _startAction;

    private void Awake()
    {
        _startAction = _startActionRef.ToInputAction();
        
        _startAction.Enable();
        _startAction.performed += _ => StartGame();
    }

    public void StartGame()
    {
        if (GameManager.Instance.CurrentState == GameManager.GameState.Playing)
            return;
        
        GameManager.Instance.ChangeState(GameManager.GameState.Playing);
    }
}
