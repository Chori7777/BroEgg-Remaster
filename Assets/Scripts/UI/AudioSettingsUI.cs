using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Awake()
    {
        musicSlider.onValueChanged.AddListener(value => SettingsManager.MusicVolume = value);
        sfxSlider.onValueChanged.AddListener(value => SettingsManager.SFXVolume = value);
    }

    private void OnEnable()
    {
        musicSlider.SetValueWithoutNotify(SettingsManager.MusicVolume);
        sfxSlider.SetValueWithoutNotify(SettingsManager.SFXVolume);
    }
}
