using UnityEngine;

public class CollectiblePickup : MonoBehaviour
{
    [SerializeField] ObjectiveType objectiveType;

    [SerializeField] AudioClip pickupSound;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ObjectiveManager manager =
                FindAnyObjectByType<ObjectiveManager>();

            if (manager == null)
            {
                Debug.LogError("ObjectiveManager not found!");
                return;
            }

            if (objectiveType == ObjectiveType.GasContainer ||
                objectiveType == ObjectiveType.Painting)
            {
                manager.CompleteObjective(objectiveType);

                Destroy(gameObject);
            }

            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }
        }
    }
}