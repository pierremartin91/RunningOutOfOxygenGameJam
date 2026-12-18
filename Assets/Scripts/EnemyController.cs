using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEditor.Experimental.GraphView;

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyController : MonoBehaviour, IInteractable
{
    public Transform Target;
    public NavMeshAgent Agent;

    [SerializeField] private Transform[] _patrolPoints;

    [SerializeField] private float _patrolWaitTime = 2.0f;
    [SerializeField] private float _stopAtDistance = 0.5f;
    [SerializeField] GameObject _noticeSign;

    private int _currentPatrolIndex;
    private bool _isWaiting;
    private bool _suspiscious;

    [SerializeField] private float _oxygenLevel;
    [SerializeField] private float _maxOxygenLevel;
    [SerializeField] private float _depletionSpeed;
    [SerializeField] private float _noticeTime;
    [SerializeField] private float _timeToNotice;
    private float _timeWaited;
    [SerializeField] private float _timeToWaitAtPatrolPoint;

    [SerializeField] private VisionCone _visionCone;
    [SerializeField] private GameObject _URPvisionCone;

    [SerializeField] private Image _healthBar;

    private Player _player = null;

    private bool _deathSound = false;


    enum EnemyState
    {
        Patrol,
        NoticePlayer,
    }

    EnemyState _currentState = EnemyState.Patrol;

    public void UpdateEnemyController()
    {
        if (_oxygenLevel > 0.0f)
        {

            switch (_currentState)
            {
                case EnemyState.Patrol:
                    Patrol();
                    break;

                case EnemyState.NoticePlayer:
                    Notice();
                    break;
            }
        }
        else
        {
            transform.Rotate(Vector3.right, 90);
            _URPvisionCone.SetActive(false);

            if (!_deathSound)
            {
                AudioManager.Instance.PlayerLoopStop();
                AudioManager.Instance.PlayerRandomOneShot();
                _deathSound = true;
            }
                
        }

        _healthBar.fillAmount = OxygenPercentageLeft();

    }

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
        _noticeSign.gameObject.SetActive(false);
    }

    public float OxygenPercentageLeft()
    {
        return _oxygenLevel / _maxOxygenLevel;
    }

    public float CurrentOxygenAmount()
    {
        return _oxygenLevel;
    }

    public float MaxOxygenAmount()
    {
        return _maxOxygenLevel;
    }

    public bool CanSeePlayer()
    {
        return _visionCone.PlayerInVision();
    }

    private void Patrol()
    {
        //if (_isWaiting) return;
        if (!Agent.pathPending && Agent.remainingDistance <= _stopAtDistance)
        {
            //StartCoroutine(routine: WaitAtPatrolPoint());

            _isWaiting = true;
            Agent.isStopped = true;

        }

        if(_isWaiting)
        {
            _timeWaited += Time.deltaTime;
            if(_timeWaited >= _timeToWaitAtPatrolPoint)
            {
                _isWaiting = false;
                _timeWaited = 0;
                Agent.isStopped = false;
                GoToNextPatrolPoint();
            }
        }

    }

    //private IEnumerator WaitAtPatrolPoint()
    //{
    //    _isWaiting = true;
    //    Agent.isStopped = true;

    //    yield return new WaitForSeconds(_patrolWaitTime);

        
    //    _isWaiting = false;

    //}

    public float SiphonOxygen()
    {
        float oxygenSiphoned = _depletionSpeed * Time.deltaTime;

       _oxygenLevel = _oxygenLevel - oxygenSiphoned;
        return oxygenSiphoned;
    }

    private void GoToNextPatrolPoint()
    {
        if (_patrolPoints.Length == 0) return;

        Agent.SetDestination(_patrolPoints[_currentPatrolIndex].position);
        _currentPatrolIndex = (_currentPatrolIndex + 1) % _patrolPoints.Length;

    }

    public void NoticePlayerState(Player player)
    {
        _player = player;
        _currentState = EnemyState.NoticePlayer;
    }

    private void Notice()
    {

        //if(_suspiscious == true)
        //{
        //    Suspicious();
        //}

        _noticeTime += Time.deltaTime;
        transform.LookAt(_player.transform);
        //VOICE LINE GOES HERE

        _noticeSign.gameObject.SetActive(true);



        if (_noticeTime >= _timeToNotice)
        {
            //_suspiscious = true;
            _currentState = EnemyState.Patrol;
            _noticeTime = 0;
            _noticeSign.gameObject.SetActive(false);
        } 
        

    }

    //private void Suspicious()
    //{
        

    //    //make the exclaimation point visible 
    //    //sus for a couple seconds then set sus to false and back on patrol 
    //    //if you are noticed while the crew member is sus -----
    //}
}
//ideally have enemy patrol between two variable points on the navmesh, w8ing there for a while
//having a siphon oxygen method
//having a collider for noticing the player and looking at the player if they're not crouching
//all the states, patrol, wait, look at player, etc
//having a cone of vision that checks if player has grabbed an item within that cone