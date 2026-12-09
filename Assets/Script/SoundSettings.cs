using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider volumeSlider;
    private const string MasterVolume = "MasterVolume";
    
    private const string UiVolume = "UIVolume";
    private void Awake()
    {
        volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        volumeSlider.onValueChanged.AddListener(SetUiVolume);
        
    }

    private void Update()
    {
        if (PlayerPrefs.HasKey(MasterVolume))
        {
            volumeSlider.value = PlayerPrefs.GetFloat(MasterVolume);
        }
    }
    private void SetMasterVolume(float value)
    {
        SetVolume(MasterVolume, value);
    }
    
    private void SetUiVolume(float value)
    {
        SetVolume(UiVolume, value);
    }

    private void SetVolume(string paramName, float volume)
    {
        
        PlayerPrefs.SetFloat(paramName, volume);
        mixer.SetFloat("Master", MathF.Log10(volume) * 20);
    }
}
