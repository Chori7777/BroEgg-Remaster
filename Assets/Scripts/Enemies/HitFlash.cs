using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] protected Color flashColor = Color.red;
    [SerializeField] protected float duration = 0.12f;

    private Color original;
    private Coroutine routine;

    protected virtual void Awake()
    {
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        original = sprite.color;
    }

    public virtual void Flash()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FlashRoutine());
    }

    protected virtual IEnumerator FlashRoutine()
    {
        sprite.color = flashColor;
        yield return new WaitForSeconds(duration);
        sprite.color = original;
        routine = null;
    }
}