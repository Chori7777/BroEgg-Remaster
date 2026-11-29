using UnityEngine;

public class BossKnightEnemy : Boss
{
    [Header("Referencias")]
    public SpearController spear;
    public AfterImageSpawner afterImages;

    // En cada Vector2: x = tranquilo (vida llena), y = furioso (vida casi en 0)
    [Header("Persecucion")]
    public Vector2 chaseDuration = new Vector2(3f, 1.2f);
    public Vector2 chaseSpeedMultiplier = new Vector2(1f, 1.4f);
    public float stabTriggerDistance = 2.2f;
    public float minChaseTime = 0.4f;

    [Header("Estocada")]
    public Vector2 stabWindup = new Vector2(0.7f, 0.35f);
    public Vector2 stabRecovery = new Vector2(0.8f, 0.4f);
    public float stabThrustTime = 0.2f;
    public float stabPullBack = 0.4f;
    public float stabLungeMultiplier = 2f;
    public float stabAimDelay = 0.25f;
    public float afterImageInterval = 0.03f;

    [Header("Teletransporte")]
    public float teleportVanishTime = 0.2f;
    public float teleportRecovery = 0.3f;
    public Vector2 teleportDistance = new Vector2(3.5f, 5.5f);
    public int teleportTrailImages = 6;

    [Header("Apuntado y fluidez")]
    public float minAimDistance = 0.6f;
    public float acceleration = 25f;
    public float deceleration = 40f;

    [Header("Esferas")]
    public KnightOrb orbPrefab;
    public Vector2 orbCount = new Vector2(8f, 14f);
    public Vector2 orbWindup = new Vector2(1f, 0.6f);
    public Vector2 orbLaunchInterval = new Vector2(0.08f, 0.04f);
    public Vector2 orbRecovery = new Vector2(0.8f, 0.3f);
    public float orbRingRadius = 1.6f;
    public float orbSpinSpeed = 240f;
    public float orbDamageMultiplier = 0.5f;

    [Header("Clon (espejo)")]
    public float cloneDuration = 6f;
    public float cloneSpawnDistance = 3.5f;
    public Vector2 cloneWindup = new Vector2(0.6f, 0.35f);
    public Vector2 cloneRecovery = new Vector2(0.4f, 0.25f);

    [Header("Fase en conjunto")]
    [Range(0f, 1f)] public float enrageThreshold = 0.5f;

    [System.NonSerialized] public bool isClone;
    [System.NonSerialized] public BossKnightEnemy leader;
    protected override bool IsRealBoss => !isClone;

    BossKnightEnemy activeClone;
    KnightCloneController cloneController;

    public IEnemyBehavior LastAttack { get; private set; }
    public Vector2 PlayerPosition => player.transform.position;
    public int AttackDamage => stats.Damage;

    StateMachine machine;
    EnemyBrain brain;
    IEnemyBehavior chase, teleport, current;
    KnightStab stab;
    KnightOrbRing orbRing;
    KnightSummonClone summon;

    readonly PositionHistory history = new PositionHistory();
    Vector2 delayedPlayerPosition;
    Vector2 lastAimDir = Vector2.right;

    public float Aggression => isClone && leader != null ? leader.Aggression : 1f - Mathf.Clamp01((float)stats.Health / stats.MaxHealth);
    public float Scaled(Vector2 range) => Mathf.Lerp(range.x, range.y, Aggression);
    public bool Enraged => stats.MaxHealth > 0 && (float)stats.Health / stats.MaxHealth <= enrageThreshold;

    protected override void Update()
    {
        base.Update();
        if (player == null) return;

        if (machine == null) CreateBrain();

        // Al entrar en furia, invoca el clon permanente si no existe
        if (!isClone && Enraged && activeClone == null) SpawnClone();

        history.Record(player.transform.position);
        delayedPlayerPosition = history.Get(stabAimDelay);

        machine.UpdateMachine();

        bool mirroring = cloneController != null && cloneController.IsMirroring;
        if (current.IsFinished && !mirroring)
        {
            if (current == chase) { current = brain.Next(); LastAttack = current; }
            else if (current == teleport) current = chase;
            else current = teleport;

            machine.ChangeState(current);
            BroadcastToClone();
        }
    }

    // --- Sincronizacion de estados ---
    void BroadcastToClone()
    {
        if (isClone || activeClone == null || !Enraged) return;

        KnightAction action = KnightAction.Chase;
        if (current == stab) action = KnightAction.Stab;
        else if (current == orbRing) action = KnightAction.OrbRing;
        else if (current == summon) action = KnightAction.Summon;
        else if (current == teleport) action = KnightAction.Teleport;

        activeClone.Mirror(action);
    }

    public void Mirror(KnightAction action)
    {
        if (machine == null) return;
        IEnemyBehavior target = action switch
        {
            KnightAction.Stab => stab,
            KnightAction.OrbRing => orbRing,
            KnightAction.Teleport => teleport,
            _ => chase
        };

        if (target != null && target != current)
        {
            current = target;
            machine.ChangeState(current);
        }
    }

    void CreateBrain()
    {
        if (afterImages == null) afterImages = GetComponent<AfterImageSpawner>();

        machine = new StateMachine();
        brain = new EnemyBrain(false);

        stab = new KnightStab(this);
        orbRing = new KnightOrbRing(this);
        summon = new KnightSummonClone(this);

        brain.Add(stab);
        brain.Add(orbRing);
        if (!isClone) brain.Add(summon);

        chase = new KnightChase(this);
        teleport = new KnightTeleport(this);
        current = chase;
        machine.ChangeState(current);
    }

    // --- Distancias y apuntado ---
    public float DistanceToPlayer() => Vector2.Distance(player.transform.position, transform.position);
    Vector2 StraightDirToPlayer() => ((Vector2)(player.transform.position - transform.position)).normalized;
    public Vector2 DirToPlayer() => DistanceToPlayer() < 3f ? StraightDirToPlayer() : base.GetChaseDirection().normalized;

    Vector2 AimDirTo(Vector2 target)
    {
        Vector2 d = target - (Vector2)transform.position;
        if (d.magnitude > minAimDistance) lastAimDir = d.normalized;
        return lastAimDir;
    }
    public Vector2 AimDirToPlayer() => AimDirTo(player.transform.position);
    public Vector2 AimDirToDelayedPlayer() => AimDirTo(delayedPlayerPosition);

    // --- Movimiento ---
    public void Move(Vector2 dir, float multiplier)
    {
        Vector2 target = dir * stats.Speed * multiplier;
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, target, acceleration * Time.deltaTime);
    }

    public void Brake() => rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, Vector2.zero, deceleration * Time.deltaTime);
    public void HardStop() => rb.linearVelocity = Vector2.zero;

    // --- Teletransporte ---
    public void TeleportAroundPlayer()
    {
        Vector3 from = transform.position;
        Vector3 to = from;

        for (int i = 0; i < 12; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float dist = Random.Range(teleportDistance.x, teleportDistance.y);
            Vector3 candidate = player.transform.position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * dist;

            if (PathfindingManager.Instance == null || PathfindingManager.Instance.IsWalkable(candidate))
            {
                to = candidate;
                break;
            }
        }

        rb.position = to;
        transform.position = to;
        rb.linearVelocity = Vector2.zero;

        if (afterImages != null) afterImages.SpawnTrail(from, to, teleportTrailImages);
    }

    // --- Invocacion ---
    public BossKnightEnemy SpawnClone()
    {
        if (activeClone != null)
        {
            if (Enraged) return activeClone;
            Destroy(activeClone.gameObject);
        }

        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * cloneSpawnDistance;

        GameObject go = Object.Instantiate(gameObject, transform.position + offset, Quaternion.identity);
        BossKnightEnemy clone = go.GetComponent<BossKnightEnemy>();
        clone.isClone = true;
        clone.leader = this;
        clone.Initialize(LevelManager.Instance.CurrentRound);
        clone.CreateBrain();

        // Delega toda la configuracion visual y de ciclo de vida al componente del clon
        KnightCloneController ctrl = go.GetComponent<KnightCloneController>() ?? go.AddComponent<KnightCloneController>();
        ctrl.InitializeAsClone(this, cloneDuration);
        clone.cloneController = ctrl;

        activeClone = clone;
        return clone;
    }

    protected override void Die()
    {
        if (activeClone != null) Destroy(activeClone.gameObject);
        base.Die();
    }
}