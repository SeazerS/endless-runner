using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    public AudioSource musicSource;
    public Slider musicSlider;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);

        musicSource.volume = savedVolume;
        musicSlider.value = savedVolume;

        musicSlider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float volume)
    {
        musicSource.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }
}
