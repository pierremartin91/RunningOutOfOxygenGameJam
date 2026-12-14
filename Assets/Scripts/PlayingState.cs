using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayingState : State
{
    [SerializeField] private InputActionReference _pauseInput;

    private void Awake()
    {
    }

    private void OnEnable()
    {
    }
    private void OnDisable()
    {
    }

    public override void EnterState()
    {
    }

    public override void ExitState()
    {
    }


    public override void UpdateState()
    {
        base.UpdateState();

        if (_pauseInput.action.WasPressedThisFrame())
        {
            Debug.Log("Pausing game");
            GameManager.Instance.SwitchState<PauseState>();
        }

    }
}
