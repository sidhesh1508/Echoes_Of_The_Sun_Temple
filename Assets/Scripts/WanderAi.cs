using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class WanderAi : MonoBehaviour
{
    [SerializeField] private float wanderRadius = 8f;
    [SerializeField] private float waitAtDestination = 1.5f;
    [SerializeField] private float sampleDistance = 2f;

    private NavMeshAgent agent;
    private Vector3 startingPoint;
    private float waitTimer;
    private bool hasDestination;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        startingPoint = transform.position;
    }

    private void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        if (!hasDestination)
        {
            ChooseDestination();
            return;
        }

        if (agent.pathPending)
            return;

        if (agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.1f))
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitAtDestination)
            {
                hasDestination = false;
                waitTimer = 0f;
            }
        }
        else
        {
            waitTimer = 0f;
        }
    }

    private void ChooseDestination()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 randomPoint =
                startingPoint + Random.insideUnitSphere * wanderRadius;

            randomPoint.y = startingPoint.y;

            if (NavMesh.SamplePosition(
                    randomPoint,
                    out NavMeshHit hit,
                    sampleDistance,
                    agent.areaMask)
                && agent.SetDestination(hit.position))
            {
                hasDestination = true;
                return;
            }
        }
    }
}