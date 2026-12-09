using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
    [SerializeField] float restoreAngle = 70f;
    [SerializeField] float addIntensity = 3f;

    [SerializeField] AudioClip pickupSound;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // The flashlight is a child of the Player, so search the children.
            FlashLightSystem flashlight = other.GetComponentInChildren<FlashLightSystem>();
            if (flashlight == null)
            {
                return;
            }
            flashlight.RestoreLightAngle(restoreAngle);
            flashlight.AddLightIntensity(addIntensity);
            Destroy(gameObject);
        }

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }
    }
}
