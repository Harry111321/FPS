using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;

    [SerializeField] private Slider SFXSlider;

    [SerializeField] private AudioMixer mixer;

    private void Start()
    {
        RefreshSettings();
    }

    public void RefreshSettings()
    {
        musicSlider.value = Settings.Music;

        SFXSlider.value = Settings.SFX;

        Apply();
    }

    public void Apply()
    {
        Settings.Music = musicSlider.value;

        Settings.SFX = SFXSlider.value;

        mixer.SetFloat("MusicVolume", Mathf.Log10(Settings.Music) * 20);

        mixer.SetFloat("SFXVolume", Mathf.Log10(Settings.SFX) * 20);
    }
}
