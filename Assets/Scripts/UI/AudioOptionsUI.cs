using UnityEngine;
using UnityEngine.UI;

public class AudioOptionsUI : MonoBehaviour
{
    [Header("Sliders de UI")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Claves de guardado")]
    [SerializeField] private string musicPrefKey = "MusicVolume";
    [SerializeField] private string sfxPrefKey = "SFXVolume";

    [Header("Valores por defecto")]
    [Range(0f, 1f)][SerializeField] private float defaultMusicVolume = 0.8f;
    [Range(0f, 1f)][SerializeField] private float defaultSfxVolume = 0.8f;

    private bool isInitializing = false;

    private void Awake()
    {
        ConfigureSliderRange(musicSlider);
        ConfigureSliderRange(sfxSlider);
    }

    private void OnEnable()
    {
        LoadAndSyncUI();
        RegisterListeners();
    }

    private void OnDisable()
    {
        UnregisterListeners();
        PlayerPrefs.Save();
    }

    private void ConfigureSliderRange(Slider slider)
    {
        if (slider == null) return;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
    }

    private void LoadAndSyncUI()
    {
        isInitializing = true;

        float savedMusic = PlayerPrefs.GetFloat(musicPrefKey, defaultMusicVolume);
        float savedSfx = PlayerPrefs.GetFloat(sfxPrefKey, defaultSfxVolume);

        if (musicSlider != null)
            musicSlider.value = savedMusic;

        if (sfxSlider != null)
            sfxSlider.value = savedSfx;

        ApplyMusicVolume(savedMusic, savePref: false);
        ApplySFXVolume(savedSfx, savePref: false);

        isInitializing = false;
    }

    private void RegisterListeners()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged);
    }

    private void UnregisterListeners()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(OnMusicSliderChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(OnSFXSliderChanged);
    }

    private void OnMusicSliderChanged(float value)
    {
        if (isInitializing) return;
        ApplyMusicVolume(value, savePref: true);
    }

    private void OnSFXSliderChanged(float value)
    {
        if (isInitializing) return;
        ApplySFXVolume(value, savePref: true);
    }

    private void ApplyMusicVolume(float value, bool savePref)
    {
        float clamped = Mathf.Clamp01(value);

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(clamped);

        if (savePref)
            PlayerPrefs.SetFloat(musicPrefKey, clamped);
    }

    private void ApplySFXVolume(float value, bool savePref)
    {
        float clamped = Mathf.Clamp01(value);

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(clamped);

        if (savePref)
            PlayerPrefs.SetFloat(sfxPrefKey, clamped);
    }

    // Opcional: botón "Restablecer valores"
    public void ResetToDefaults()
    {
        isInitializing = true;

        if (musicSlider != null) musicSlider.value = defaultMusicVolume;
        if (sfxSlider != null) sfxSlider.value = defaultSfxVolume;

        ApplyMusicVolume(defaultMusicVolume, savePref: true);
        ApplySFXVolume(defaultSfxVolume, savePref: true);

        PlayerPrefs.Save();
        isInitializing = false;
    }
}