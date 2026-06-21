using UnityEngine;


// AI state machine met drie staten: Patrol → Chase → Attack op basis van afstand tot speler
public class AIModule : MonoBehaviour, IInput
{
    private enum AIState { Patrol, Chase, Attack }

    private AIState _currentState = AIState.Patrol;

    [SerializeField] private float detectionRange    = 6f;
    [SerializeField] private float attackTriggerRange = 1.8f;
    [SerializeField] private float patrolDistance    = 3f;


    private Transform _playerTransform;
    private Vector2   _patrolCenter;
    private Vector2   _patrolTarget;
    private bool      _patrollingRight = true;


    public Vector2 MoveDirection  { get; private set; }
    public bool    AttackPressed  { get; private set; }
    public Vector2 AttackDirection { get; private set; }


    private void Awake()
    {
        _patrolCenter = transform.position;
        _patrolTarget = _patrolCenter + Vector2.right * patrolDistance;
    }

    private void Start()
    {
        var player = GameManager.Instance?.Player ?? FindAnyObjectByType<PlayerController>();
        if (player != null)
            _playerTransform = player.transform;
    }

    private void Update()
    {
        if (_playerTransform == null) return;

        TransitionState();
        ExecuteState();
    }


    private void TransitionState()
    {
        float distance = Vector2.Distance(transform.position, _playerTransform.position);

        AIState nextState;

        if (distance <= attackTriggerRange)
            nextState = AIState.Attack;
        else if (distance <= detectionRange)
            nextState = AIState.Chase;
        else
            nextState = AIState.Patrol;

        if (nextState != _currentState)
            EnterState(nextState);
    }
    private void ExecuteState()
    {
        switch (_currentState)
        {
            case AIState.Patrol: ExecutePatrol(); break;
            case AIState.Chase:  ExecuteChase();  break;
            case AIState.Attack: ExecuteAttack(); break;
        }
    }

    private void EnterState(AIState newState)
    {
        _currentState = newState;

        AttackPressed = false;
        MoveDirection = Vector2.zero;
    }


    private void ExecutePatrol()
    {
        UpdatePatrolTarget();
        MoveDirection  = (_patrolTarget - (Vector2)transform.position).normalized;
        AttackDirection = MoveDirection;
        AttackPressed  = false;
    }

    private void ExecuteChase()
    {
        MoveDirection  = (_playerTransform.position - transform.position).normalized;
        AttackDirection = MoveDirection;
        AttackPressed  = false;
    }

    private void ExecuteAttack()
    {
        MoveDirection  = Vector2.zero;
        AttackDirection = (_playerTransform.position - transform.position).normalized;
        AttackPressed  = true;
    }


    private void UpdatePatrolTarget()
    {
        if (Vector2.Distance(transform.position, _patrolTarget) >= 0.3f) return;

        _patrollingRight = !_patrollingRight;
        _patrolTarget = _patrolCenter + (_patrollingRight ? Vector2.right : Vector2.left) * patrolDistance;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackTriggerRange);
    }
}
