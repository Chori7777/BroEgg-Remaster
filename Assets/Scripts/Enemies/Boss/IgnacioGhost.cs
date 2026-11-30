using UnityEngine;

// Fantasma que va hacia el jugador y le hace dano al tocarlo
public class IgnacioGhost : MonoBehaviour
{
    [SerializeField] private float speed = 7f;
    [SerializeField] private float lifeTime = 6f;
    [SerializeField] private float steering = 2f;

    Rigidbody2D rb;
    Transform player;
    int damage;
    float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("IgnacioGhost: falta el Rigidbody2D en el prefab");
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    public void Launch(Vector2 direction, int damage)
    {
        this.damage = damage;
        timer = lifeTime;
        rb.linearVelocity = direction.normalized * speed;
    }

    void Update()
    {
        if (player != null)
        {
            Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, dir * speed, steering * Time.deltaTime);
        }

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
