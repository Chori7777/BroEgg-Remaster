using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class IgnacioDemonBoss : Boss
{
    [Header("Referencias")]
    public BossVisualFacade visual;          // facade con cuerpo, aura, after images y flash

    [Header("Ocultarse en la oscuridad")]
    public Vector2 darkPointOffset = new Vector2(4f, 0f);   // 2 puntos a los lados del jugador
    public Vector2 hideSpeed = new Vector2(3f, 7f);         // x = tranquilo, y = furioso
    public Vector2 hideDuration = new Vector2(1.6f, 0.6f);
    public float arrivalDistance = 0.4f;

    [Header("Oleada de llamas")]
    public IgnacioFlame flamePrefab;
    public Vector2 flameCount = new Vector2(10f, 16f);
    public Vector2 flameInterval = new Vector2(0.12f, 0.06f);
    public Vector2 flameFallSpeed = new Vector2(4f, 7f);
    public float flameDescend = 6f;
    public float sweepHalfWidth = 14f;
    public float flameTopOffset = 1.5f;
    public float flameColumnHeight = 1f;

    [Header("Segunda forma - clon del jugador")]
    [Range(0f, 1f)] public float phase2Threshold = 0.6f;
    [Range(0f, 1f)] public float phase3Threshold = 0.2f;
    public PlayerClone clonePrefab;
    public float cloneSpawnDistance = 3f;
    public Vector2 cloneWindup = new Vector2(0.6f, 0.35f);

    [Header("After images")]
    public Vector2 afterImageInterval = new Vector2(0.3f, 0.12f);
    public float afterImageRadius = 1.2f;

    [Header("Ataque: cruz giratoria + laser")]
    public IgnacioBolt boltPrefab;
    public IgnacioLaser laserPrefab;
    public Vector2 crossWindup = new Vector2(0.9f, 0.5f);
    public Vector2 crossVolleys = new Vector2(3f, 5f);
    public Vector2 crossVolleyInterval = new Vector2(0.18f, 0.1f);
    public int crossArms = 4;
    public float crossSpinStep = 22.5f;
    public float laserActiveTime = 0.3f;
    public Vector2 crossCooldown = new Vector2(6f, 3.5f);

    [Header("Copias del jugador (senuelos)")]
    public Vector2 decoyInterval = new Vector2(5f, 2.5f);
    public float decoySpawnDistance = 6f;
    public int maxDecoys = 3;
    public float decoyLifeTime = 6f;
    public Vector2 decoyShootInterval = new Vector2(2f, 1.2f);

    [Header("Teletransporte por cercania")]
    public float teleportMinDistance = 3.5f;
    public float teleportCooldown = 1.5f;
    public int teleportTrailImages = 6;
    public float teleportWanderTime = 1.6f;     // cuanto merodea despues de tepearse
    public float teleportWanderSpeed = 3f;      // que tan rapido se mueve alrededor del punto
    public float teleportWanderRadius = 2.5f;   // radio alrededor de donde se tepeo

    [Header("Limpiar arena")]
    public bool clearArenaOnSpawn = true;
    public bool destroyFloorOnSpawn = true;     // borra tambien el piso (PapuMap), no solo los obstaculos

    [Header("Introduccion")]
    public float spawnIntroTime = 2.5f;         // segundos que espera quieto antes de arrancar el combate

    public int Phase { get; private set; } = 1;
    public bool IsHidden { get; private set; }
    public int AttackDamage => stats.Damage;
    public PlayerClone ActiveClone => activeClone;
    public Vector2 PlayerPosition => player.transform.position;
    public bool CanSummonClone => Phase == 2 && activeClone == null && clonePrefab != null;
    public bool CanCrossLaser => crossCooldownTimer <= 0f && boltPrefab != null;

    public float Aggression => 1f - Mathf.Clamp01((float)stats.Health / stats.MaxHealth);
    public float Scaled(Vector2 range) => Mathf.Lerp(range.x, range.y, Aggression);

    StateMachine machine;
    EnemyBrain brain;
    IEnemyBehavior current, darkHide;
    IgnacioFlameSweep flameSweep;
    IgnacioSummonClone summon;
    IgnacioCrossLaser crossLaser;

    PlayerClone activeClone;
    readonly List<PlayerClone> decoys = new List<PlayerClone>();
    float darkSide = 1f;
    float afterImageTimer, decoyTimer, crossCooldownTimer, teleportTimer;
    float teleportWanderTimer;
    Vector2 teleportWanderCenter, teleportWanderTarget;
    float introTimer;

    protected override void Start()
    {
        base.Start();

        if (visual == null) visual = GetComponent<BossVisualFacade>();

        if (clearArenaOnSpawn) ClearArena();

        introTimer = spawnIntroTime;
    }

    protected override void Update()
    {
        base.Update();
        if (player == null) return;

        // Introduccion: aparece el jefe y recien despues de unos segundos arranca la pelea
        if (introTimer > 0f)
        {
            introTimer -= Time.deltaTime;
            HardStop();
            return;
        }

        if (machine == null) CreateBrain();

        if (crossCooldownTimer > 0f) crossCooldownTimer -= Time.deltaTime;
        if (teleportTimer > 0f) teleportTimer -= Time.deltaTime;

        UpdatePhase();
        machine.UpdateMachine();

        if (current.IsFinished)
        {
            if (current == darkHide) current = brain.Next();
            else current = darkHide;

            machine.ChangeState(current);
        }

        SpawnDecoys();
        TryTeleportAway();
        SpawnAfterImages();
        UpdateTeleportWander();
    }

    void CreateBrain()
    {
        machine = new StateMachine();
        brain = new EnemyBrain(true);

        flameSweep = new IgnacioFlameSweep(this);
        summon = new IgnacioSummonClone(this);
        crossLaser = new IgnacioCrossLaser(this);

        brain.Add(summon);
        brain.Add(crossLaser);
        brain.Add(flameSweep);

        darkHide = new IgnacioDarkHide(this);
        current = darkHide;
        machine.ChangeState(current);
    }

    void UpdatePhase()
    {
        if (Phase >= 3) return;

        float ratio = stats.MaxHealth > 0 ? (float)stats.Health / stats.MaxHealth : 1f;

        if (Phase == 1 && ratio <= phase2Threshold) Phase = 2;
        else if (Phase == 2 && ratio <= phase3Threshold) EnterPhase3();
    }

    void EnterPhase3()
    {
        Phase = 3;
        Appear();

        if (current == darkHide)
        {
            current = flameSweep;
            machine.ChangeState(current);
        }
    }

    public override void TakeDamage(int damage)
    {
        if (IsHidden) return;   // mientras esta oculto en la oscuridad no recibe dano
        base.TakeDamage(damage);
    }

    public void Vanish()
    {
        IsHidden = true;
        if (visual != null) visual.Vanish();
        HardStop();
    }

    public void Appear()
    {
        IsHidden = false;
        if (visual != null) visual.Appear();
    }

    // Devuelve el siguiente punto oscuro, alternando izquierda y derecha del jugador
    public Vector2 NextDarkPoint()
    {
        darkSide *= -1f;
        Vector2 p = player.transform.position;
        return new Vector2(p.x + darkPointOffset.x * darkSide, p.y + darkPointOffset.y);
    }

    public void MoveToward(Vector2 target, float speed)
    {
        Vector2 dir = target - (Vector2)transform.position;
        rb.linearVelocity = dir.sqrMagnitude > 0.0001f ? dir.normalized * speed : Vector2.zero;
    }

    public void HardStop() => rb.linearVelocity = Vector2.zero;
    public void Brake() => rb.linearVelocity = Vector2.zero;

    // Toma los limites visibles de la camara para barrer de izquierda a derecha
    public void GetSweepBounds(out float left, out float right, out float top)
    {
        Camera cam = Camera.main;
        if (cam != null && cam.orthographic)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            Vector3 c = cam.transform.position;
            left = c.x - halfWidth;
            right = c.x + halfWidth;
            top = c.y + halfHeight + flameTopOffset;
        }
        else
        {
            left = transform.position.x - sweepHalfWidth;
            right = transform.position.x + sweepHalfWidth;
            top = transform.position.y + 6f;
        }
    }

    public void SpawnFlame(Vector2 position)
    {
        if (flamePrefab == null) return;
        IgnacioFlame flame = Object.Instantiate(flamePrefab, position, Quaternion.identity);

        if (flameColumnHeight != 1f)
        {
            Vector3 scale = flame.transform.localScale;
            flame.transform.localScale = new Vector3(scale.x, scale.y * flameColumnHeight, scale.z);
        }

        flame.Launch(Scaled(flameFallSpeed), AttackDamage);
    }

    public PlayerClone SpawnPlayerClone()
    {
        if (clonePrefab == null) return null;

        Vector2 dir = Random.insideUnitCircle.normalized;
        Vector3 position = transform.position + (Vector3)(dir * cloneSpawnDistance);

        PlayerClone clone = Object.Instantiate(clonePrefab, position, Quaternion.identity);
        clone.Init(this, AttackDamage);
        activeClone = clone;
        return clone;
    }

    void SpawnAfterImages()
    {
        if (visual == null || IsHidden) return;

        afterImageTimer += Time.deltaTime;
        if (afterImageTimer < Scaled(afterImageInterval)) return;

        afterImageTimer = 0f;
        Vector2 offset = Random.insideUnitCircle * afterImageRadius;
        visual.SpawnAfterImage(offset);
    }

    // --- Cruz giratoria + laser ---

    public void StartCrossCooldown() => crossCooldownTimer = Scaled(crossCooldown);

    public void SpawnCross(float baseAngle, int arms)
    {
        if (boltPrefab == null) return;

        float step = 360f / Mathf.Max(1, arms);
        for (int i = 0; i < arms; i++)
        {
            float a = (baseAngle + step * i) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            IgnacioBolt bolt = Object.Instantiate(boltPrefab, transform.position, Quaternion.identity);
            bolt.Launch(dir, AttackDamage);
        }
    }

    public IgnacioLaser SpawnLaserTelegraph(Vector2 direction)
    {
        if (laserPrefab == null) return null;
        IgnacioLaser laser = Object.Instantiate(laserPrefab, transform.position, Quaternion.identity);
        laser.Telegraph(transform.position, direction);
        return laser;
    }

    public void FireLaser(IgnacioLaser laser, Vector2 direction)
    {
        if (laser == null) return;
        laser.Fire(transform.position, direction, AttackDamage, laserActiveTime);
    }

    // --- Copias del jugador (senuelos) ---

    void SpawnDecoys()
    {
        if (clonePrefab == null || boltPrefab == null) return;

        for (int i = decoys.Count - 1; i >= 0; i--)
            if (decoys[i] == null) decoys.RemoveAt(i);

        decoyTimer += Time.deltaTime;
        if (decoys.Count >= maxDecoys || decoyTimer < Scaled(decoyInterval)) return;

        decoyTimer = 0f;
        Vector2 dir = Random.insideUnitCircle.normalized;
        Vector3 position = player.transform.position + (Vector3)(dir * decoySpawnDistance);

        PlayerClone decoy = Object.Instantiate(clonePrefab, position, Quaternion.identity);
        decoy.decoyLifeTime = decoyLifeTime;
        decoy.shootInterval = Scaled(decoyShootInterval);
        decoy.boltPrefab = boltPrefab;
        decoy.InitDecoy(this, AttackDamage);
        decoys.Add(decoy);
    }

    // --- Teletransporte cuando el jugador se le acerca demasiado ---

    void TryTeleportAway()
    {
        if (IsHidden || player == null || teleportTimer > 0f) return;
        if (Vector2.Distance(transform.position, player.transform.position) > teleportMinDistance) return;

        teleportTimer = teleportCooldown;

        Vector2 p = player.transform.position;
        Vector2 left = new Vector2(p.x - darkPointOffset.x, p.y + darkPointOffset.y);
        Vector2 right = new Vector2(p.x + darkPointOffset.x, p.y + darkPointOffset.y);
        Vector2 target = Vector2.Distance(transform.position, left) >= Vector2.Distance(transform.position, right) ? left : right;

        Vector3 from = transform.position;
        transform.position = target;
        rb.position = target;
        HardStop();

        if (visual != null) visual.SpawnTrail(from, target, teleportTrailImages);

        // Despues de tepearse no se queda plantado: merodea alrededor del punto
        teleportWanderCenter = target;
        teleportWanderTarget = PickWanderPoint();
        teleportWanderTimer = teleportWanderTime;
    }

    // Se mueve alrededor del punto al que se tepeo para no quedar estatico
    void UpdateTeleportWander()
    {
        if (teleportWanderTimer <= 0f || IsHidden) return;

        teleportWanderTimer -= Time.deltaTime;

        Vector2 pos = transform.position;
        if (Vector2.Distance(pos, teleportWanderTarget) < 0.3f)
            teleportWanderTarget = PickWanderPoint();

        Vector2 dir = (teleportWanderTarget - pos).normalized;
        rb.linearVelocity = dir * teleportWanderSpeed;
    }

    Vector2 PickWanderPoint()
    {
        return teleportWanderCenter + Random.insideUnitCircle * teleportWanderRadius;
    }

    // --- Limpiar la arena (borra los tiles de obstaculos y los bordes del mapa) ---

    void ClearArena()
    {
        GameObject[] borders = GameObject.FindGameObjectsWithTag("BorderMap");
        for (int i = 0; i < borders.Length; i++) Destroy(borders[i]);

        GameObject obstacles = GameObject.FindGameObjectWithTag("ObstacleGrid");
        if (obstacles != null)
        {
            Tilemap[] tilemaps = obstacles.GetComponentsInChildren<Tilemap>(true);
            for (int i = 0; i < tilemaps.Length; i++) tilemaps[i].ClearAllTiles();
        }

        PathfindingManager pm = PathfindingManager.Instance;
        if (pm == null) return;

        // Ademas de los obstaculos, se lleva puesto el piso (PapuMap)
        if (destroyFloorOnSpawn) pm.ClearFloorTiles();

        pm.RebuildGraph();
    }

    public void OnCloneDefeated()
    {
        activeClone = null;
        if (Phase < 3) EnterPhase3();
    }

    protected override void Die()
    {
        if (activeClone != null) Destroy(activeClone.gameObject);
        for (int i = 0; i < decoys.Count; i++)
            if (decoys[i] != null) Destroy(decoys[i].gameObject);
        decoys.Clear();
        base.Die();
    }
}
