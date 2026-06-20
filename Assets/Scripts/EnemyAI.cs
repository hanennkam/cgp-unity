using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Patrol,
    Chase,
    Attack
}

public class EnemyAI : MonoBehaviour
{
    [Header("AI Settings")]
    public EnemyState currentState = EnemyState.Patrol;
    public float detectionRadius = 8f;
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackCooldown = 2f;
    public float patrolRadius = 15f;
    public float patrolWaitTime = 2f;

    [Header("References")]
    public Transform player;
    public LayerMask playerLayer;

    private NavMeshAgent agent;
    private float lastAttackTime = -99f;
    private Vector3 patrolTarget;
    private float patrolWaitTimer;
    private bool isWaitingAtWaypoint;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        SetNewPatrolTarget();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case EnemyState.Patrol:
                Patrol(distanceToPlayer);
                break;
            case EnemyState.Chase:
                Chase(distanceToPlayer);
                break;
            case EnemyState.Attack:
                Attack(distanceToPlayer);
                break;
        }
    }

    void Patrol(float distanceToPlayer)
    {
        // Check if player is in detection range
        if (distanceToPlayer <= detectionRadius)
        {
            SwitchState(EnemyState.Chase);
            return;
        }

        if (isWaitingAtWaypoint)
        {
            agent.isStopped = true;
            patrolWaitTimer -= Time.deltaTime;
            if (patrolWaitTimer <= 0f)
            {
                isWaitingAtWaypoint = false;
                SetNewPatrolTarget();
            }
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(patrolTarget);

            if (Vector3.Distance(transform.position, patrolTarget) < 1.5f)
            {
                isWaitingAtWaypoint = true;
                patrolWaitTimer = patrolWaitTime;
            }
        }
    }

    void Chase(float distanceToPlayer)
    {
        // If player gets too far, go back to patrol
        if (distanceToPlayer > detectionRadius)
        {
            SwitchState(EnemyState.Patrol);
            return;
        }

        // If within attack range, attack
        if (distanceToPlayer <= attackRange)
        {
            SwitchState(EnemyState.Attack);
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    void Attack(float distanceToPlayer)
    {
        // If player moves out of attack range, chase
        if (distanceToPlayer > attackRange)
        {
            SwitchState(EnemyState.Chase);
            return;
        }

        // If player moves out of detection, go patrol
        if (distanceToPlayer > detectionRadius)
        {
            SwitchState(EnemyState.Patrol);
            return;
        }

        agent.isStopped = true;
        FaceTarget(player.position);

        if (Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            DealDamageToPlayer();
        }
    }

    void DealDamageToPlayer()
    {
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage((int)attackDamage);
        }
    }

    void FaceTarget(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
        }
    }

    void SwitchState(EnemyState newState)
    {
        currentState = newState;
    }

    void SetNewPatrolTarget()
    {
        Vector3 randomDirection = Random.insideUnitSphere * patrolRadius;
        randomDirection += transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, patrolRadius, NavMesh.AllAreas))
        {
            patrolTarget = hit.position;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}