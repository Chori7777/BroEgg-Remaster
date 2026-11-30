using System.Collections.Generic;
using UnityEngine;
using UnityEngine.WSA;

// Copia visual del jugador con IA: dashea hacia el jugador dejando orbes.
// Al morir (o al acabarse su tiempo) suelta todos los orbes, que se dirigen al jugador.
public class PlayerClone : MonoBehaviour, IDamageable
{
    [Header("Vida")]
    public int health = 40;

    [Header("Distorsion")]
    public SpriteRenderer[] distortionRenderers;
    public float frecuenciaBase = 20f;
    public float frecuenciaMax = 90f;
    public float velocidadBase = 2f;
    public float velocidadMax = 8f;

    [Header("Vida util")]
    public float lifeTime = 12f;

    [Header("Dash")]
    public float dashSpeed = 12f;
    public float dashDuration = 0.18f;
    public Vector2 dashPause = new Vector2(0.9f, 0.5f);

    [Header("Orbes")]
    public IgnacioOrb orbPrefab;
    public float orbDropInterval = 0.9f;
    public int maxOrbs = 8;

    [Header("Senuelo (copia que solo molesta)")]
    public IgnacioBolt boltPrefab;
    public float shootInterval = 1.5f;
    public float decoyLifeTime = 6f;
    [HideInInspector] public bool isDecoy;

    IgnacioDemonBoss boss;
    Rigidbody2D rb;
    Transform player;
    readonly List<IgnacioOrb> orbs = new List<IgnacioOrb>();
    readonly List<Material> distortionMats = new List<Material>();

    int damage, maxHealth;
    float lifeTimer, dashTimer, dashCooldown, orbTimer, shootTimer;
    bool dashing;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("PlayerClone: falta el Rigidbody2D en el prefab");
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        maxHealth = health;

        if (distortionRenderers == null || distortionRenderers.Length == 0)
            distortionRenderers = GetComponentsInChildren<SpriteRenderer>();

        for (int i = 0; i < distortionRenderers.Length; i++)
            if (distortionRenderers[i] != null)
                distortionMats.Add(distortionRenderers[i].material);
    }

    public void Init(IgnacioDemonBoss owner, int damage)
    {
        boss = owner;
        this.damage = damage;
        isDecoy = false;
        dashCooldown = Random.Range(dashPause.x, dashPause.y);
    }

    // Copia que solo molesta: no suelta orbes ni avanza la fase, cada tanto dispara al jugador.
    public void InitDecoy(IgnacioDemonBoss owner, int damage)
    {
        boss = owner;
        this.damage = damage;
        isDecoy = true;
        lifeTime = decoyLifeTime;
        shootTimer = Random.Range(0.2f, shootInterval);
        dashCooldown = Random.Range(dashPause.x, dashPause.y);
    }

    void Update()
    {
        UpdateDistortion();

        lifeTimer += Time.deltaTime;
        if (lifeTimer >= lifeTime) { Detonate(); return; }

        if (isDecoy) UpdateShooting();

        if (player == null) return;

        if (dashing)
        {
            dashTimer += Time.deltaTime;
            if (dashTimer >= dashDuration)
            {
                dashing = false;
                rb.linearVelocity = Vector2.zero;
                dashCooldown = Random.Range(dashPause.x, dashPause.y);
            }
        }
        else
        {
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, Vector2.zero, 30f * Time.deltaTime);

            dashCooldown -= Time.deltaTime;
            if (dashCooldown <= 0f) StartDash();
        }

        orbTimer += Time.deltaTime;
        if (orbTimer >= orbDropInterval)
        {
            orbTimer = 0f;
            DropOrb();
        }
    }

    void StartDash()
    {
        dashing = true;
        dashTimer = 0f;

        Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
        if (dir.sqrMagnitude < 0.01f) dir = Random.insideUnitCircle.normalized;

        rb.linearVelocity = dir * dashSpeed;
        DropOrb();
    }

    void DropOrb()
    {
        if (isDecoy) return;
        if (orbPrefab == null || orbs.Count >= maxOrbs) return;

        IgnacioOrb orb = Instantiate(orbPrefab, transform.position, Quaternion.identity);
        orb.Drop(damage);
        orbs.Add(orb);
    }

    void UpdateShooting()
    {
        if (boltPrefab == null || player == null) return;

        shootTimer -= Time.deltaTime;
        if (shootTimer > 0f) return;

        shootTimer = shootInterval;
        Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
        IgnacioBolt bolt = Instantiate(boltPrefab, transform.position, Quaternion.identity);
        bolt.Launch(dir, damage);
    }

    void Detonate()
    {
        for (int i = 0; i < orbs.Count; i++)
            if (orbs[i] != null) orbs[i].Launch();
        orbs.Clear();

        if (boss != null && !isDecoy) boss.OnCloneDefeated();
        Destroy(gameObject);
    }

    void UpdateDistortion()
    {
        if (maxHealth <= 0 || distortionMats.Count == 0) return;

        float t = 1f - Mathf.Clamp01((float)health / maxHealth);
        float frecuencia = Mathf.Lerp(frecuenciaBase, frecuenciaMax, t);
        float velocidad = Mathf.Lerp(velocidadBase, velocidadMax, t);

        for (int i = 0; i < distortionMats.Count; i++)
        {
            distortionMats[i].SetFloat("_Frecuencia", frecuencia);
            distortionMats[i].SetFloat("_Velocidad", velocidad);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0) Detonate();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.CompareTag("Player"))
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();
            if (damageable != null) damageable.TakeDamage(damage);
            Destroy(gameObject);
        }
      
    }
}
