using UnityEngine;

public class IgnacioLaser : MonoBehaviour
{
    [SerializeField] private float length = 30f;
    [SerializeField] private float thickness = 0.9f;
    [SerializeField] private float telegraphThickness = 0.12f;
    [SerializeField] private float fadeTime = 0.25f;

    SpriteRenderer sr;
    BoxCollider2D col;
    int damage;
    bool firing;
    float activeTimer, fadeTimer;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        if (col != null) col.isTrigger = true;
        Place(transform.position, transform.right, false);
    }

    public void Telegraph(Vector3 origin, Vector2 direction)
    {
        firing = false;
        fadeTimer = 0f;
        Place(origin, direction, false);
    }

    public void Fire(Vector3 origin, Vector2 direction, int damage, float activeTime)
    {
        this.damage = damage;
        firing = true;
        activeTimer = activeTime;
        fadeTimer = 0f;
        Place(origin, direction, true);
    }

    void Place(Vector3 origin, Vector2 direction, bool active)
    {
        Vector2 dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;

        transform.position = origin + (Vector3)(dir * (length * 0.5f));
        transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        float spriteWidth = (sr != null && sr.sprite != null) ? sr.sprite.bounds.size.x : 1f;
        float spriteHeight = (sr != null && sr.sprite != null) ? sr.sprite.bounds.size.y : 1f;
        transform.localScale = new Vector3(length / Mathf.Max(0.0001f, spriteWidth),
                                           (active ? thickness : telegraphThickness) / Mathf.Max(0.0001f, spriteHeight), 1f);

        if (sr != null)
        {
            Color c = sr.color;
            c.a = active ? 1f : 0.35f;
            sr.color = c;
        }

        if (col != null) col.enabled = active;
    }

    void Update()
    {
        if (!firing) return;

        activeTimer -= Time.deltaTime;
        if (activeTimer > 0f) return;

        fadeTimer += Time.deltaTime;
        if (sr != null)
        {
            Color c = sr.color;
            c.a = Mathf.Clamp01(1f - fadeTimer / fadeTime);
            sr.color = c;
        }

        if (fadeTimer >= fadeTime) IgnacioProjectilePool.Instance.Recycle(this);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!firing || activeTimer <= 0f) return;
        if (!collision.CompareTag("Player")) return;

        IDamageable damageable = collision.GetComponent<IDamageable>();
        if (damageable != null) damageable.TakeDamage(damage);
    }
}
