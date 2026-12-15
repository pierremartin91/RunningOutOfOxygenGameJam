using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.VirtualTexturing;

public class PauseState : State
{
    [SerializeField] private InputActionReference _pauseInput;
    [SerializeField] private GameObject _pauseText;

    private void Awake()
    {
    }

    private void OnEnable()
    {;
    }
    private void OnDisable()
    {
    }

    public override void EnterState()
    {
        _pauseText.SetActive(true);
    }

    public override void ExitState()
    {
        _pauseText.SetActive(false);
    }


    public override void UpdateState()
    {
        base.UpdateState();

        if (_pauseInput.action.WasPressedThisFrame())
        {
            Debug.Log("Resuming game");
            GameManager.Instance.SwitchState<PlayingState>();
        }
    }
}