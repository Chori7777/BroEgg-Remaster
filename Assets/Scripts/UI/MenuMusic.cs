using UnityEngine;

public class MenuMusic : MonoBehaviour
{
    [SerializeField] private SoundID menuMusicId = SoundID.MenuMusic;
    [SerializeField] private float fadeDuration = 0.8f;

    private void Start()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusic(menuMusicId, fadeDuration);
    }
}