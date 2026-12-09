using UnityEngine;
using StarterAssets;

public class DeathHandler : MonoBehaviour
{
    [SerializeField] Canvas gameOverUi;

    [SerializeField] GameAudioManager audioManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        gameOverUi.enabled = false;
    }

    public void ProcessDeath()
    {
        gameOverUi.enabled = true;

        Time.timeScale = 0;

        Cursor.lockState = CursorLockMode.None;

        Cursor.visible = true;

        GetComponent<FirstPersonController>().enabled = false;

        GetComponent<StarterAssetsInputs>().cursorLocked = false;

        GetComponentInChildren<Weapon>().StopShooting();

        audioManager.PlayGameOverMusic();
    }
}
