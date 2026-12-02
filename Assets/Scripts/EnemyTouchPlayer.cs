using UnityEngine;

public class EnemyTouchPlayer : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float touchDistance = 1.1f;

    private void Update()
    {
        if (player == null || GameManager.Instance == null)
            return;

        if (Vector3.Distance(transform.position, player.position) <= touchDistance)
        {
            GameManager.Instance.LoseGame();
        }
    }
}