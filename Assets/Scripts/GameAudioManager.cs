using UnityEngine;
using UnityEngine.Audio;

public class GameAudioManager : MonoBehaviour
{
    [SerializeField] AudioSource gameOverAudio;

    [SerializeField] AudioSource victoryAudio;

    [SerializeField] AudioSource backgroundMusic;

    [SerializeField] AudioMixer mixer;

    private void Start()
    {
        // Load saved volume settings
        Settings.Music = PlayerPrefs.GetFloat("Music", 0.7f);

        Settings.SFX = PlayerPrefs.GetFloat("SFX", 0.7f);

        ApplyVolumeSettings();
    }

    public void ApplyVolumeSettings()
    {
        mixer.SetFloat("MusicVolume", Settings.Music <= 0 ? -80f : Mathf.Log10(Settings.Music) * 20);

        mixer.SetFloat("SFXVolume", Settings.SFX <= 0 ? -80f : Mathf.Log10(Settings.SFX) * 20);
    }

    public void PlayGameOverMusic()
    {
        backgroundMusic.Stop();

        victoryAudio.Stop();

        gameOverAudio.Play();
    }

    public void PlayVictoryMusic()
    {
        backgroundMusic.Stop();

        gameOverAudio.Stop();

        victoryAudio.Play();
    }
}