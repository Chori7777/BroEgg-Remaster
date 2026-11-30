using System.Collections;
using UnityEngine;

// Variante de HitFlash para jefes con varias partes de sprite.
// Pinta TODOS los SpriteRenderer de golpe y, al destellar, respeta el alpha que
// cada parte tenga en ese momento (para no pisar el ocultarse/aparecer del jefe).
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
        // Si el jefe se oculta o desactiva a mitad del flash, restauramos igual
        // para que no quede teñido la próxima vez que aparezca.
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
            c.a = cached[i].color.a; // Mantenemos el alpha actual de cada pieza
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
            c.a = cached[i].color.a; // Mantenemos el alpha actual de cada pieza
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

        // Guardamos los colores originales UNA SOLA VEZ al inicializar,
        // nunca durante un golpe.
        for (int i = 0; i < cached.Length; i++)
        {
            if (cached[i] != null)
                originals[i] = cached[i].color;
        }
    }
}