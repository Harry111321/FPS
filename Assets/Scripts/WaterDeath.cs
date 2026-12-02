using UnityEngine;

public class WaterDeath : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DeathHandler deathHandler =
                other.GetComponent<DeathHandler>();

            if (deathHandler != null)
            {
                deathHandler.ProcessDeath();
            }
        }
    }
}