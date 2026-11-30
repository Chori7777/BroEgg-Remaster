using UnityEngine;

// Facade de lo visual del jefe: cuerpo, after images y flash.
// El jefe llama metodos de alto nivel (Vanish/Appear/SpawnTrail) y el Facade resuelve los renderers.
public class BossVisualFacade : MonoBehaviour
{
    [Header("Cuerpo")]
    public SpriteRenderer[] bodyRenderers;

    [Header("After images")]
    public AfterImageSpawner afterImageSpawner;

    HitFlash hitFlash;

    void Awake()
    {
        hitFlash = GetComponent<HitFlash>();

        if (afterImageSpawner == null) afterImageSpawner = GetComponent<AfterImageSpawner>();

        // Si no se asignaron a mano, toma todos los sprites del jefe
        if (bodyRenderers == null || bodyRenderers.Length == 0)
            bodyRenderers = GetComponentsInChildren<SpriteRenderer>(true);
    }

    public void SetBodyAlpha(float alpha)
    {
        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            Color c = bodyRenderers[i].color;
            c.a = alpha;
            bodyRenderers[i].color = c;
        }
    }

    public void Vanish()
    {
        SetBodyAlpha(0f);
    }

    public void Appear()
    {
        SetBodyAlpha(1f);
    }

    public void Flash()
    {
        if (hitFlash != null) hitFlash.Flash();
    }

    public void SpawnAfterImage(Vector3 offset)
    {
        if (afterImageSpawner != null) afterImageSpawner.Spawn(offset);
    }

    public void SpawnTrail(Vector3 from, Vector3 to, int count)
    {
        if (afterImageSpawner != null) afterImageSpawner.SpawnTrail(from, to, count);
    }
}
