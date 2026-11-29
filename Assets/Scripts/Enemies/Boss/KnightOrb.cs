using UnityEngine;

public class KnightOrb : MonoBehaviour
{
    [SerializeField] private float speed = 9f;
    [SerializeField] private float lifeTime = 4f;

    Rigidbody2D rb;
    Transform owner;
    int damage;
    bool launched;
    float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("KnightOrb: falta el Rigidbody2D en el prefab");
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    public void Init(Transform owner, int damage)
    {
        this.owner = owner;
        this.damage = damage;
    }

    public void Launch(Vector2 direction)
    {
        launched = true;
        timer = lifeTime;
        rb.linearVelocity = direction.normalized * speed;
    }

    void Update()
    {
        // Si el jefe muere con esferas todavia en el anillo, desaparecen
        if (!launched && owner == null) { Destroy(gameObject); return; }

        if (!launched) return;
        timer -= Time.deltaTime;
        if (timer <= 0f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!launched) return;   // en el anillo no hace daño
        if (collision.CompareTag("Player"))
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();
            if (damageable != null) damageable.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (!collision.isTrigger && collision.GetComponentInParent<Enemy>() == null)
        {
            Destroy(gameObject);   // paredes y obstaculos
        }
    }
}