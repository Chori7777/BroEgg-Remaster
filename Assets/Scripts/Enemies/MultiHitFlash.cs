using System.Collections;
using UnityEngine;

public class MultiHitFlash : HitFlash
{
    [SerializeField] private SpriteRenderer[] sprites;
    [SerializeField] private bool includeInactive = true;

    private SpriteRenderer[] cached;
    private Color[] originals;
    private Coroutine routine;

    private void Awake()
    {
        Cache();
    }

    public override void Flash()
    {
        Cache();

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FlashRoutine());
    }

    protected override IEnumerator FlashRoutine()
    {
        ApplyColor(flashColor);

        yield return new WaitForSeconds(duration);

        RestoreOriginals();
        routine = null;
    }

    private void OnDisable()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }
        RestoreOriginals();
    }

    private void ApplyColor(Color targetColor)
    {
        if (cached == null) return;

        for (int i = 0; i < cached.Length; i++)
        {
            if (cached[i] == null) continue;
            Color c = targetColor;
            c.a = cached[i].color.a;
            cached[i].color = c;
        }
    }

    private void RestoreOriginals()
    {
        if (cached == null) return;

        for (int i = 0; i < cached.Length; i++)
        {
            if (cached[i] == null) continue;
            Color c = originals[i];
            c.a = cached[i].color.a;
            cached[i].color = c;
        }
    }

    private void Cache()
    {
        if (cached != null && cached.Length > 0) return;

        cached = (sprites != null && sprites.Length > 0)
            ? sprites
            : GetComponentsInChildren<SpriteRenderer>(includeInactive);

        originals = new Color[cached.Length];

        for (int i = 0; i < cached.Length; i++)
        {
            if (cached[i] != null)
                originals[i] = cached[i].color;
        }
    }
}