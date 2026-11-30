using UnityEngine;

// Llama que cae hacia abajo y dana al jugador
public class IgnacioFlame : MonoBehaviour
{
    [SerializeField] private float lifeTime = 6f;

    Rigidbody2D rb;
    int damage;
    float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("IgnacioFlame: falta el Rigidbody2D en el prefab");
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    public void Launch(float fallSpeed, int damage)
    {
        this.damage = damage;
        timer = lifeTime;
        rb.linearVelocity = Vector2.down * fallSpeed;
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
