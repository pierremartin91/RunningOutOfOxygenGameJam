using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayingState : State
{
    [Header("Inputs Settings")]
    [SerializeField] private InputActionReference _pauseInput;
    [SerializeField] private InputActionReference _interactAction;

    [Header("Player reference")]
    [SerializeField] Player _player;

    [Header("Interaction Settings")]
    [SerializeField] private float _interactionRange = 5.0f;

    private List<EnemyController> _crewMembers = new List<EnemyController>();

    private EnemyController _currentSiphonEnemy = null;

    private void Awake()
    {
    }
    public void AddCrewmate(EnemyController crewmate)
    {
        _crewMembers.Add(crewmate);
    }

    private void OnEnable()
    {
    }

    private void OnDisable()
    {
    }

    private void Interact()
    {
        Debug.Log("Interact button pressed.");

        // Ray from screen to game
        Ray ray = Camera.main.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {

            IInteractable interactable = hit.collider != null ? hit.collider.gameObject.GetComponentInParent<IInteractable>() : null;

            // Check if the clicked object is interactable
            if (interactable != null)
            {
                Debug.Log("Interactable clicked");

                if (_interactionRange > Vector3.Distance(_player.transform.position, hit.transform.position))
                    interactable.OnInteract(_player);
                else
                    Debug.Log("Out of range");



            }

            Debug.Log("No interactable clicked");
        }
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

        _player.UpdatePlayer();

        // To bed used once crewmembers automatically populate the playingstate
        foreach (EnemyController crewMember in _crewMembers)
        {
            crewMember.UpdateEnemyController();
            if (crewMember.CanSeePlayer())
            {
                Debug.Log("Player in view");

                if (_player.IsSiphoning())
                {
                    _player.StopSiphoning();
                    // TODO - IMPLEMENT SCORE REDUCTION AND LIFE LOST HERE
                }
            }

        }

        // Interaction
        if (_interactAction.action.WasPressedThisFrame())
        {
            Interact();
        }

        // Pause
        if (_pauseInput.action.WasPressedThisFrame())
        {
            Debug.Log("Pausing game");
            GameManager.Instance.SwitchState<PauseState>();
        }

    }
}
