using UnityEngine;

// Gestiona el ciclo de vida, las colisiones y los efectos visuales de un clon espejo
public class KnightCloneController : MonoBehaviour
{
    [Header("Tiempo y transparencia")]
    public float duration = 6f;
    public float alpha = 0.5f;

    [Header("Aspecto")]
    public Color cloneColor = new Color(0.4f, 0.9f, 1f, 1f);
    public Color outlineColor = new Color(0.1f, 0.7f, 1f, 1f);
    public float outlineScale = 1.15f;

    [Header("Glitch / parpadeo")]
    public float pulseSpeed = 6f;
    public float pulseAmplitude = 0.15f;
    public float glitchInterval = 0.08f;
    public float glitchAmount = 0.06f;

    BossKnightEnemy boss;
    BossKnightEnemy leader;
    float remainingLife;
    SpriteRenderer[] renderers;
    SpriteRenderer[] outlines;
    float glitchTimer;

    public bool IsMirroring => leader != null && leader.Enraged;

    // Configura este GameObject como un clon subordinado al jefe original
    public void InitializeAsClone(BossKnightEnemy originalLeader, float customDuration)
    {
        leader = originalLeader;
        duration = customDuration;
        remainingLife = duration;
        boss = GetComponent<BossKnightEnemy>();

        DisableBodyHitbox();
        SetupVisuals();
    }

    void Update()
    {
        // Si no estamos en modo espejo sincronizado, descuenta tiempo de vida
        if (!IsMirroring)
        {
            remainingLife -= Time.deltaTime;
            if (remainingLife <= 0f)
            {
                Destroy(gameObject);
                return;
            }
        }

        UpdateVisuals();
    }

    // Desactiva los colliders del cuerpo pero mantiene activa la lanza
    void DisableBodyHitbox()
    {
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>(true);
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].GetComponentInParent<SpearController>() != null) continue;
            colliders[i].enabled = false;
        }
    }

    // Tiñe los sprites y genera los contornos duplicados
    void SetupVisuals()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        outlines = new SpriteRenderer[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].color = cloneColor;
            outlines[i] = CreateOutline(renderers[i]);
        }

        UpdateVisuals();
    }

    SpriteRenderer CreateOutline(SpriteRenderer source)
    {
        GameObject go = new GameObject("CloneOutline");
        go.transform.SetParent(source.transform, false);
        go.transform.localScale = Vector3.one * outlineScale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = source.sprite;
        sr.flipX = source.flipX;
        sr.flipY = source.flipY;
        sr.sortingLayerID = source.sortingLayerID;
        sr.sortingOrder = source.sortingOrder - 1;
        sr.color = outlineColor;
        return sr;
    }

    void UpdateVisuals()
    {
        float pulse = alpha;
        if (pulseSpeed > 0f) pulse += Mathf.Sin(Time.time * pulseSpeed) * pulseAmplitude;
        pulse = Mathf.Clamp(pulse, 0.05f, 1f);

        Color body = cloneColor; body.a = pulse;
        Color edge = outlineColor; edge.a = pulse;

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].color = body;
            outlines[i].color = edge;
        }

        glitchTimer += Time.deltaTime;
        if (glitchTimer < glitchInterval) return;
        glitchTimer = 0f;

        Vector3 jitter = new Vector3(
            Random.Range(-glitchAmount, glitchAmount),
            Random.Range(-glitchAmount, glitchAmount), 0f);

        for (int i = 0; i < outlines.Length; i++)
            outlines[i].transform.localPosition = jitter;
    }
}