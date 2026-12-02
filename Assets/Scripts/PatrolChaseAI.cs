using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PatrolChaseAI : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float detectionRadius = 8f;
    [SerializeField] private float loseChaseDistance = 12f;
    [SerializeField] private float chaseUpdateInterval = 0.2f;
    [SerializeField] private float noiseAlertDuration = 5f;

    private NavMeshAgent agent;
    private int currentPatrolIndex;
    private bool isChasing;
    private float chaseTimer;
    private float noiseAlertEndTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            currentPatrolIndex = 0;
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
    }

    public void HearNoise()
    {
        if (target == null || !agent.isOnNavMesh)
            return;

        isChasing = true;
        chaseTimer = 0f;
        noiseAlertEndTime = Time.time + noiseAlertDuration;
    }

    private void Update()
    {
        if (target == null || patrolPoints == null ||
            patrolPoints.Length == 0 || !agent.isOnNavMesh)
        {
            return;
        }

        float distanceToPlayer =
            Vector3.Distance(transform.position, target.position);

        bool noiseAlertActive = Time.time < noiseAlertEndTime;

        if (!isChasing &&
            (distanceToPlayer <= detectionRadius || noiseAlertActive))
        {
            isChasing = true;
            chaseTimer = 0f;
        }
        else if (isChasing && !noiseAlertActive &&
                 distanceToPlayer >= loseChaseDistance)
        {
            isChasing = false;
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }

        if (isChasing)
        {
            chaseTimer -= Time.deltaTime;

            if (chaseTimer <= 0f)
            {
                agent.SetDestination(target.position);
                chaseTimer = chaseUpdateInterval;
            }

            return;
        }

        Patrol();
    }

    private void Patrol()
    {
        if (agent.pathPending)
            return;

        if (!agent.hasPath ||
            agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            currentPatrolIndex =
                (currentPatrolIndex + 1) % patrolPoints.Length;

            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
    }
}