using UnityEngine;

// Proyectil recto del jefe (se usa en la cruz giratoria).
public class IgnacioBolt : MonoBehaviour
{
    [SerializeField] private float speed = 7f;
    [SerializeField] private float lifeTime = 4f;

    Rigidbody2D rb;
    int damage;
    float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("IgnacioBolt: falta el Rigidbody2D en el prefab");
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    public void Launch(Vector2 direction, int damage)
    {
        this.damage = damage;
        timer = lifeTime;
        rb.linearVelocity = direction.normalized * speed;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();
            if (damageable != null) damageable.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (!collision.isTrigger && collision.GetComponentInParent<Enemy>() == null)
        {
            Destroy(gameObject);
        }
    }
}
