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

    [Header("Score Settings")]
    [SerializeField] private int _noticedScorePenalty = 10;
    [SerializeField] private int _crewmateDiedScorePenalty = 50;
    [SerializeField] private int _itemSecuredScoreIncrease = 25;

    private List<EnemyController> _crewMembers = new List<EnemyController>();

    // might not be necessary
    private EnemyController _currentSiphonEnemy = null;

    private int _playerScore = 0;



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

                // If in range of interaction
                if (_interactionRange > Vector3.Distance(_player.transform.position, hit.transform.position))
                {
                    // check if collider is enemy or not
                    if (hit.collider.gameObject.CompareTag("Enemy"))
                    {
                        Debug.Log("CompareTag Enemy success");
                        foreach (EnemyController crewMember in _crewMembers)
                        {
                            if (crewMember.CanSeePlayer())
                            {
                                // TODO voiceline for trying to siphon from the front
                                Debug.Log("Trying to siphon while in vision");
                                return;
                            }
                        }
                        interactable.OnInteract(_player);
                    }
                    // check if collider is item
                    if (hit.collider.gameObject.GetComponent<Item>() != null)
                    {
                        foreach (EnemyController crewMember in _crewMembers)
                        {
                            if (crewMember.CanSeePlayer())
                            {
                                // TODO crewMember.NoticePlayer
                                Debug.Log("Grabbed item while observed");
                                _playerScore -= _noticedScorePenalty;
                                crewMember.NoticePlayerState(_player);
                            }
                        }
                        interactable.OnInteract(_player);
                        _playerScore += _itemSecuredScoreIncrease;

                        AudioManager.Instance.PlayerOneShot(AudioManager.Instance.ButtonPressSFX);
                    }
                    if (hit.collider.gameObject.GetComponent<RepairBench>() != null)
                        interactable.OnInteract(_player);
                }
                else
                    Debug.Log("Out of range");
            }
            else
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
                //Debug.Log("Player in view");

                if (_player.IsSiphoning())
                {
                    _player.StopSiphoning();
                    _playerScore -= _noticedScorePenalty;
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
