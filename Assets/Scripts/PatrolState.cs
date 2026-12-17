using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class PatrolState : MonoBehaviour
{
  public Transform Target;
  public NavMeshAgent Agent;

  [SerializeField] private Transform[] _patrolPoints;

  [SerializeField] private float _patrolWaitTime = 2.0f;
  [SerializeField] private float _stopAtDistance = 0.5f;

  private int _currentPatrolIndex;
  private bool _isWaiting;

  [SerializeField] private float _oxygenLevel;
  [SerializeField] private float _depletionSpeed;

  [SerializeField] private VisionCone _visionCone;

  //private void OnEnable()
  //{
  //  Register();
  //}

  //private IEnumerator RetryRegistration()
  //{
  //  yield return null;

  //  if (GameManager.Instance != null)
  //    GameManager.Instance.AddCrewmate(this);
  //}

  //private void Register()
  //{
  //  if (GameManager.Instance != null)
  //  {
  //    GameManager.Instance.AddCrewmate(this);
  //  }
  //  else
  //  {
  //    StartCoroutine(RetryRegistration());
  //  }
  //}

  private void Awake()
  {
    Agent = GetComponent<NavMeshAgent>();

  }
  public void StartPatrol()
  {
    GoToNextPatrolPoint();
  }

  //public bool CanSeePlayer()
  //{
  //  return _visionCone.PlayerInVision();
  //}

  //public void UpdateEnemyController()
  //{
  //  Patrol();
  //  //Agent.SetDestination(Target.position);
  //}

  public void Patrol()
  {
    if (_isWaiting) return;
    if (!Agent.pathPending && Agent.remainingDistance <= _stopAtDistance)
    {
      StartCoroutine(routine: WaitAtPatrolPoint());
    }

  }

  private IEnumerator WaitAtPatrolPoint()
  {
    _isWaiting = true;
    Agent.isStopped = true;

    yield return new WaitForSeconds(_patrolWaitTime);

    Agent.isStopped = false;
    GoToNextPatrolPoint();
    _isWaiting = false;

  }

  private void GoToNextPatrolPoint()
  {
    if (_patrolPoints.Length == 0) return;

    Agent.SetDestination(_patrolPoints[_currentPatrolIndex].position);
    _currentPatrolIndex = (_currentPatrolIndex + 1) % _patrolPoints.Length;

  }

}
