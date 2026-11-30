using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioDatabase database;

    [Header("Sources de música (para crossfade)")]
    [SerializeField] private AudioSource musicSourceA;
    [SerializeField] private AudioSource musicSourceB;

    [Header("Pool de SFX")]
    [SerializeField] private int sfxPoolSize = 8;

    private AudioSource[] sfxPool;
    private int sfxPoolIndex = 0;
    private AudioSource activeMusicSource;
    private Coroutine crossfadeCoroutine;


    [Header("Volumen general")]
    [Range(0f, 1f)][SerializeField] private float musicVolumeMaster = 1f;
    [Range(0f, 1f)][SerializeField] private float sfxVolumeMaster = 1f;


    private readonly Dictionary<AudioSource, float> sourceLevels = new();


    private AudioClip pausedMusicClip;
    private float pausedMusicTime = 0f;
    private bool hasPausedMusic = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        BuildSFXPool();
        activeMusicSource = musicSourceA;
        sourceLevels[musicSourceA] = musicSourceA.volume;
        sourceLevels[musicSourceB] = musicSourceB.volume;
        SetMusicVolume(SettingsManager.MusicVolume);
        SetSFXVolume(SettingsManager.SFXVolume);
    }

    // Volumen maestro 

    /// <summary>Llamado por SettingsManager cuando el slider de música cambia</summary>
    public void SetMusicVolume(float vol)
    {
        musicVolumeMaster = Mathf.Clamp01(vol);
        musicSourceA.volume = sourceLevels[musicSourceA] * musicVolumeMaster;
        musicSourceB.volume = sourceLevels[musicSourceB] * musicVolumeMaster;
    }

    /// <summary>Llamado por SettingsManager cuando el slider de SFX cambia</summary>
    public void SetSFXVolume(float vol)
    {
        sfxVolumeMaster = Mathf.Clamp01(vol);
        foreach (AudioSource source in sfxPool)
            source.volume = sourceLevels[source] * sfxVolumeMaster;
    }

    public float GetMusicVolume() => musicVolumeMaster;
    public float GetSFXVolume() => sfxVolumeMaster;

    // ─── SFX ─────────────────────────────────────────────────────────

    public void PlaySFX(SoundID id)
    {
        var entry = database.Get(id);
        if (entry == null || entry.clip == null) return;

        AudioSource source = GetNextSFXSource();
        source.clip = entry.clip;
        sourceLevels[source] = entry.volume;
        source.volume = entry.volume * sfxVolumeMaster;
        source.loop = false;
        source.Play();
    }

    private AudioSource GetNextSFXSource()
    {
        for (int i = 0; i < sfxPool.Length; i++)
            if (!sfxPool[i].isPlaying) return sfxPool[i];

        AudioSource s = sfxPool[sfxPoolIndex];
        sfxPoolIndex = (sfxPoolIndex + 1) % sfxPool.Length;
        return s;
    }

    // ─── Música ──────────────────────────────────────────────────────

    public void PlayMusic(SoundID id, float fadeDuration = 0.8f)
    {
        var entry = database.Get(id);
        if (entry == null || entry.clip == null) return;

        if (activeMusicSource.clip == entry.clip && activeMusicSource.isPlaying) return;

        if (crossfadeCoroutine != null) StopCoroutine(crossfadeCoroutine);
        crossfadeCoroutine = StartCoroutine(CrossFade(entry, fadeDuration));
    }

    public void StopMusic(float fadeDuration = 0.8f)
    {
        if (crossfadeCoroutine != null) StopCoroutine(crossfadeCoroutine);
        crossfadeCoroutine = StartCoroutine(FadeOut(activeMusicSource, fadeDuration));
    }


    public void PauseMusic(float fadeDuration = 0.5f)
    {
        if (activeMusicSource == null || activeMusicSource.clip == null) return;

        pausedMusicClip = activeMusicSource.clip;
        pausedMusicTime = activeMusicSource.time;
        hasPausedMusic = true;

        if (crossfadeCoroutine != null) StopCoroutine(crossfadeCoroutine);
        crossfadeCoroutine = StartCoroutine(FadeOutAndPause(activeMusicSource, fadeDuration));
    }


    public void ResumeMusic(SoundID id, float fadeDuration = 0.5f)
    {
        var entry = database.Get(id);
        if (entry == null || entry.clip == null) return;

        // Ya está sonando esta música -> no hacer nada
        if (activeMusicSource.clip == entry.clip && activeMusicSource.isPlaying) return;

        float resumeTime = (hasPausedMusic && pausedMusicClip == entry.clip) ? pausedMusicTime : 0f;
        hasPausedMusic = false;

        if (crossfadeCoroutine != null) StopCoroutine(crossfadeCoroutine);
        crossfadeCoroutine = StartCoroutine(CrossFade(entry, fadeDuration, resumeTime));
    }

    private IEnumerator CrossFade(AudioDatabase.AudioEntry entry, float duration, float? startTime = null)
    {
        AudioSource outgoing = activeMusicSource;
        AudioSource incoming = outgoing == musicSourceA ? musicSourceB : musicSourceA;

        incoming.clip = entry.clip;
        SetMusicLevel(incoming, 0f);
        incoming.loop = entry.loop;
        if (startTime.HasValue)
            incoming.time = Mathf.Clamp(startTime.Value, 0f, Mathf.Max(0f, entry.clip.length - 0.01f));
        incoming.Play();

        float elapsed = 0f;
        float startVol = sourceLevels[outgoing];

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            SetMusicLevel(incoming, Mathf.Lerp(0f, entry.volume, t));
            SetMusicLevel(outgoing, Mathf.Lerp(startVol, 0f, t));
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        SetMusicLevel(incoming, entry.volume);
        SetMusicLevel(outgoing, 0f);
        outgoing.Stop();
        activeMusicSource = incoming;
        crossfadeCoroutine = null;
    }

    private IEnumerator FadeOut(AudioSource source, float duration)
    {
        float startVol = sourceLevels[source];
        float elapsed = 0f;
        while (elapsed < duration)
        {
            SetMusicLevel(source, Mathf.Lerp(startVol, 0f, elapsed / duration));
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        SetMusicLevel(source, 0f);
        source.Stop();
    }

    private IEnumerator FadeOutAndPause(AudioSource source, float duration)
    {
        float startVol = sourceLevels[source];
        float elapsed = 0f;
        while (elapsed < duration)
        {
            SetMusicLevel(source, Mathf.Lerp(startVol, 0f, elapsed / duration));
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        SetMusicLevel(source, 0f);
        source.Pause(); // Pause en vez de Stop: conserva el clip "vivo" en la fuente
        crossfadeCoroutine = null;
    }

    private void SetMusicLevel(AudioSource source, float level)
    {
        sourceLevels[source] = level;
        source.volume = level * musicVolumeMaster;
    }

    // ─── Setup ───────────────────────────────────────────────────────

    private void BuildSFXPool()
    {
        sfxPool = new AudioSource[sfxPoolSize];
        for (int i = 0; i < sfxPoolSize; i++)
        {
            var go = new GameObject($"SFX_{i}");
            go.transform.SetParent(transform);
            sfxPool[i] = go.AddComponent<AudioSource>();
            sourceLevels[sfxPool[i]] = 0f;
        }
    }
}

