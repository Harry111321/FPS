using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    // How much damage the player can take before it dies.
    [SerializeField] float hitPoints = 100f;

    [SerializeField] AudioSource playerHitSound;

    public void TakeDamage(float damage)
    {
        hitPoints -= damage;

        playerHitSound.PlayOneShot(playerHitSound.clip);

        if (hitPoints <= damage)
        {
            GetComponent<DeathHandler>().ProcessDeath();
        }
    }
}
