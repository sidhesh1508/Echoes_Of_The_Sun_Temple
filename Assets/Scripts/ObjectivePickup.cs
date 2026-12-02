using UnityEngine;
public class ObjectivePickup : MonoBehaviour
{
    public enum PickupType
    {
        Key,
        Relic
    }

    [SerializeField] private PickupType pickupType;
    [SerializeField] private Transform player;
    [SerializeField] private float pickupDistance = 1.5f;

    private void Update()
    {
        if (player == null || GameManager.Instance == null)
            return;

        if (Vector3.Distance(transform.position, player.position) > pickupDistance)
            return;

        if (pickupType == PickupType.Key)
        {
            GameManager.Instance.CollectKey();
            Destroy(gameObject);
        }
        else if (GameManager.Instance.CollectRelic())
        {
            Destroy(gameObject);
        }
    }
}