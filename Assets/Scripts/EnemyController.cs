using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour, IInteractable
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

    private void OnEnable()
    {
        Register();
    }

    private IEnumerator RetryRegistration()
    {
        yield return null;

        if (GameManager.Instance != null)
            GameManager.Instance.AddCrewmate(this);
    }

    private void Register()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddCrewmate(this);
        }
        else
        {
            StartCoroutine(RetryRegistration());
        }
    }
    public void OnInteract(Player player)
    {
        if (player.ToggleSiphoning(this))
            Debug.Log("Siphoning begun");
        else
            Debug.Log("Siphoning ended");
    }

    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();

    }
    private void Start()
    {
        GoToNextPatrolPoint();
    }

    public bool CanSeePlayer()
    {
        return _visionCone.PlayerInVision();
    }

    public void UpdateEnemyController()
    {
        Patrol();
        //Agent.SetDestination(Target.position);
    }

    private void Patrol()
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

    public float SiphonOxygen()
    {
        float oxygenSiphoned = _depletionSpeed * Time.deltaTime;

       _oxygenLevel = _oxygenLevel - oxygenSiphoned;
        return oxygenSiphoned;

        if (_oxygenLevel < 0)
        {
            Suffocation();
        } 
    }

    public void Suffocation()
    {
        //guy should fall over maybe??? 
        //some kinda consequence (discuss)
    }
}
//ideally have enemy patrol between two variable points on the navmesh, w8ing there for a while
//having a siphon oxygen method
//having a collider for noticing the player and looking at the player if they're not crouching
//all the states, patrol, wait, look at player, etc
//having a cone of vision that checks if player has grabbed an item within that cone