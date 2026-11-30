using UnityEngine;

// Orbe indestructible que el clon deja en el suelo.
// Al activarse espera un momento, fija la posicion del jugador UNA sola vez y se dispara hacia ahi.
public class IgnacioOrb : MonoBehaviour
{
    [SerializeField] private float speed = 9f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float aimDelay = 1f;

    Rigidbody2D rb;
    Transform player;
    int damage;
    bool launched, fired;
    float aimTimer, lifeTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("IgnacioOrb: falta el Rigidbody2D en el prefab");
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    public void Drop(int damage)
    {
        this.damage = damage;
        launched = false;
        fired = false;
        rb.linearVelocity = Vector2.zero;
    }

    public void Launch()
    {
        launched = true;
        fired = false;
        aimTimer = aimDelay;
        lifeTimer = lifeTime;
        rb.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        if (!launched) return;

        if (!fired)
        {
            aimTimer -= Time.deltaTime;
            if (aimTimer <= 0f)
            {
                fired = true;
                if (player != null)
                {
                    Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
                    rb.linearVelocity = dir * speed;
                }
            }
        }

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!launched) return;
        if (!collision.CompareTag("Player")) return;

        IDamageable damageable = collision.GetComponent<IDamageable>();
        if (damageable != null) damageable.TakeDamage(damage);
        Destroy(gameObject);
    }
}
