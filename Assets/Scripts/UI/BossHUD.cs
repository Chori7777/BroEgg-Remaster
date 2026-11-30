using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Muestra la barra de vida del jefe y los carteles de introduccion y muerte,
// con vibracion de camara y el nombre del jefe en ambos.
public class BossHUD : MonoBehaviour
{
    [Header("Barra de vida")]
    [SerializeField] private GameObject barRoot;
    [SerializeField] private Image healthFill;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private float fillSmooth = 6f;

    [Header("Cartel de intro / muerte")]
    [SerializeField] private GameObject bannerRoot;
    [SerializeField] private TMP_Text bannerText;
    [SerializeField] private string introText = "{0}";
    [SerializeField] private string deathText = "{0} DERROTADO";
    [SerializeField] private float bannerHold = 2f;
    [SerializeField] private float fadeSpeed = 3f;

    [Header("Vibracion")]
    [SerializeField] private float introShakeStrength = 0.35f;
    [SerializeField] private float introShakeDuration = 0.6f;
    [SerializeField] private float deathShakeStrength = 0.7f;
    [SerializeField] private float deathShakeDuration = 1f;

    Boss boss;
    CanvasGroup bannerGroup;
    Coroutine bannerRoutine;
    float targetFill = 1f;

    void Awake()
    {
        if (bannerRoot != null) bannerGroup = bannerRoot.GetComponent<CanvasGroup>();
        if (barRoot != null) barRoot.SetActive(false);
        if (bannerRoot != null) bannerRoot.SetActive(false);
    }

    void OnEnable()
    {
        Boss.OnBossSpawned += HandleSpawn;
        Boss.OnBossKilled += HandleDeath;
    }

    void OnDisable()
    {
        Boss.OnBossSpawned -= HandleSpawn;
        Boss.OnBossKilled -= HandleDeath;
        UnsubscribeBoss();
    }

    void HandleSpawn(Boss newBoss)
    {
        UnsubscribeBoss();
        boss = newBoss;
        boss.OnHealthChanged += HandleHealth;

        targetFill = 1f;
        if (healthFill != null) healthFill.fillAmount = 1f;
        if (barRoot != null) barRoot.SetActive(true);
        if (nameText != null) nameText.text = boss.displayName;

        ShowBanner(string.Format(introText, boss.displayName));
        Shake(introShakeStrength, introShakeDuration);
    }

    void HandleDeath(Boss deadBoss)
    {
        if (deadBoss != boss) return;

        ShowBanner(string.Format(deathText, deadBoss.displayName));
        Shake(deathShakeStrength, deathShakeDuration);

        UnsubscribeBoss();
        if (barRoot != null) barRoot.SetActive(false);
    }

    void HandleHealth(int current, int max)
    {
        targetFill = max > 0 ? (float)current / max : 0f;
    }

    void UnsubscribeBoss()
    {
        if (boss != null) boss.OnHealthChanged -= HandleHealth;
        boss = null;
    }

    void Update()
    {
        if (healthFill != null)
            healthFill.fillAmount = Mathf.Lerp(healthFill.fillAmount, targetFill, fillSmooth * Time.deltaTime);
    }

    void ShowBanner(string text)
    {
        if (bannerRoot == null) return;
        if (bannerRoutine != null) StopCoroutine(bannerRoutine);
        bannerRoutine = StartCoroutine(BannerRoutine(text));
    }

    IEnumerator BannerRoutine(string text)
    {
        if (bannerText != null) bannerText.text = text;
        bannerRoot.SetActive(true);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * fadeSpeed;
            SetBannerAlpha(Mathf.Clamp01(t));
            yield return null;
        }

        yield return new WaitForSecondsRealtime(bannerHold);

        t = 1f;
        while (t > 0f)
        {
            t -= Time.unscaledDeltaTime * fadeSpeed;
            SetBannerAlpha(Mathf.Clamp01(t));
            yield return null;
        }

        bannerRoot.SetActive(false);
        bannerRoutine = null;
    }

    void SetBannerAlpha(float alpha)
    {
        if (bannerGroup != null) bannerGroup.alpha = alpha;
    }

    void Shake(float strength, float duration)
    {
        if (ScreenShake.Instance != null) ScreenShake.Instance.Shake(strength, duration);
    }
}
