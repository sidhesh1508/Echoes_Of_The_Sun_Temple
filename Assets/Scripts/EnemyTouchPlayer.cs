using UnityEngine;

public class EnemyTouch : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        bool isPlayer = other.CompareTag("Player") ||
                        other.transform.root.CompareTag("Player");

        if (!isPlayer)
            return;

        if (GameManager.Instance != null)
            GameManager.Instance.LoseGame();
    }
}