using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class GameController : MonoBehaviour
{
  public Transform Target;
  public NavMeshAgent Agent;

  [SerializeField] private Transform[] patrolPoints;

  [SerializeField] private float patrolWaitTime = 2.0f;
  [SerializeField] private float stopAtDistance = 0.5f;

  private int currentPatrolIndex;
  private bool isWaiting;

  private void Awake()
  {
    Agent = GetComponent<NavMeshAgent>();

  }
  private void Start()
  {
    GoToNextPatrolPoint();
  }

  void Update()
  {
    Patrol();
    //Agent.SetDestination(Target.position);
  }

  private void Patrol()
  {
    if (isWaiting) return;
    if (!Agent.pathPending && Agent.remainingDistance <= stopAtDistance)
    {
      StartCoroutine(routine: WaitAtPatrolPoint());
    }

  }
   

  private IEnumerator WaitAtPatrolPoint()
  {
    isWaiting = true;
    Agent.isStopped = true;

    yield return new WaitForSeconds(patrolWaitTime);

    Agent.isStopped = false;
    GoToNextPatrolPoint();
    isWaiting = false;

  }
  

  private void GoToNextPatrolPoint()
  {
    if (patrolPoints.Length == 0) return;

    Agent.SetDestination(patrolPoints[currentPatrolIndex].position);
    currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;

  }
}
//ideally have enemy patrol between two variable points on the navmesh, w8ing there for a while
//having a siphon oxygen method
//having a collider for noticing the player and looking at the player if they're not crouching
//all the states, patrol, wait, look at player, etc
//having a cone of vision that checks if player has grabbed an item within that cone