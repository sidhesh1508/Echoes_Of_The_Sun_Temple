using TMPro;
using UnityEngine;

public class ObjectivePickup : MonoBehaviour
{
    public enum PickupType
    {
        Key,
        Statue
    }

    [SerializeField] private PickupType pickupType = PickupType.Statue;
    [SerializeField] private TMP_Text objectiveMessage;

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Pickup trigger touched by: " + other.name);

        if (collected)
            return;

        // Accept the Player object or one of its child colliders.
        bool isPlayer = other.CompareTag("Player") ||
                        other.transform.root.CompareTag("Player");

        if (!isPlayer)
        {
            Debug.Log("Ignored non-player: " + other.name);
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("No active GameManager found.");
            return;
        }

        if (pickupType == PickupType.Key)
        {
            GameManager.Instance.CollectKey();
            collected = true;
            Destroy(gameObject);
            return;
        }

        if (!GameManager.Instance.CollectStatue())
            return;

        if (objectiveMessage != null)
        {
            objectiveMessage.text =
                "Statue collected! Return to the starting gate!";
            objectiveMessage.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("ObjectiveMessage is not assigned.");
        }

        collected = true;
        Destroy(gameObject);
    }
}