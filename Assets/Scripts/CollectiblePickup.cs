using UnityEngine;

public class CollectiblePickup : MonoBehaviour
{
    [SerializeField] ObjectiveType objectiveType;

    [SerializeField] AudioSource pickupSound;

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

            pickupSound.PlayOneShot(pickupSound.clip);
        }
    }
}