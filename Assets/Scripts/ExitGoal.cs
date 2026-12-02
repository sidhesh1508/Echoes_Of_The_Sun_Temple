using UnityEngine;

public class ExitGoal : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float activationDistance = 2f;

    private void Update()
    {
        if (player == null || GameManager.Instance == null)
            return;

        if (Vector3.Distance(transform.position, player.position)
            <= activationDistance)
        {
            GameManager.Instance.TryEscape();
        }
    }
}