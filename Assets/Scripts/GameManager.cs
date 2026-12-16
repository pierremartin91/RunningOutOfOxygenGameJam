using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;


public class GameManager : StateMachine
{
    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void AddCrewmate(EnemyController crewmate)
    {
        PlayingState playingState = (PlayingState)GetState<PlayingState>();
        playingState.AddCrewmate(crewmate);
    }

    void Start()
    {
        SwitchState<PlayingState>();
    }

    void Update()
    {
        UpdateStateMachine();
    }
}
