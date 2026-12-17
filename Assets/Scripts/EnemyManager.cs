using NUnit.Framework;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{

  public static EnemyManager Instance;

  [Header("----------SCRIPTS----------")]

  [SerializeField] PatrolState patrolState;
  [SerializeField] OxygenDepletionState oxygenDepletionState;

  [SerializeField] NoticePlayerState noticePlayerState;

  [SerializeField] EnemyDeathState enemyDeathState;

  enum EnemyState
  {
    Patrol,
    NoticePlayer,

    OxygenDepletion,
    Die
  }

  EnemyState CurrentState = EnemyState.Patrol;

  void UpdateState()
  {
    switch (CurrentState)
    {
      case EnemyState.Patrol:
        patrolState.StartPatrol();
        break;

      case EnemyState.NoticePlayer:
        noticePlayerState.Notice();
        break;

      case EnemyState.OxygenDepletion:
        oxygenDepletionState.OxygenDepletion();
        break;

      case EnemyState.Die:
        enemyDeathState.Die();
        break;
    }
  }

}
