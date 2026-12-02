using UnityEngine;

public class NoiseTile : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private PatrolChaseAI patrolGuard;
    [SerializeField] private float activationDistance = 2f;
    [SerializeField] private float cooldown = 8f;

    private float nextActivationTime;
    private bool playerWasNear;

    private void Update()
    {
        if (player == null || patrolGuard == null)
            return;

        bool playerIsNear =
            Vector3.Distance(transform.position, player.position)
            <= activationDistance;

        if (playerIsNear && !playerWasNear &&
            Time.time >= nextActivationTime)
        {
            patrolGuard.HearNoise();
            nextActivationTime = Time.time + cooldown;
            Debug.Log("The cracked tile made noise!");
        }

        playerWasNear = playerIsNear;
    }
}