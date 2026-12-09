using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    // How much damage the player can take before it dies.
    [SerializeField] int hitPoints = 100;

    public HealthBar healthBar;

    [SerializeField] AudioSource playerHitSound;

    void Start()
    {
        healthBar.SetMaxHealth(hitPoints);
    }

    public void TakeDamage(int damage)
    {
        hitPoints -= damage;

        healthBar.SetHealth(hitPoints);

        playerHitSound.PlayOneShot(playerHitSound.clip);

        if (hitPoints <= 0)
        {
            GetComponent<DeathHandler>().ProcessDeath();
        }
    }
}
