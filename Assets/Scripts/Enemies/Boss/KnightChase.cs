using UnityEngine;

public enum KnightAction { Chase, Stab, OrbRing, Teleport, Summon }

public class KnightChase : IEnemyBehavior
{
    BossKnightEnemy knight; float timer;
    public KnightChase(BossKnightEnemy knight) { this.knight = knight; }

    public bool IsFinished
    {
        get
        {
            if (timer >= knight.Scaled(knight.chaseDuration)) return true;
            return timer >= knight.minChaseTime && knight.DistanceToPlayer() <= knight.stabTriggerDistance;
        }
    }

    public int GetPriority() => 0;
    public void Enter() { timer = 0f; knight.spear.SetExtension(0f); }
    public void Exit() { }

    public void UpdateState()
    {
        timer += Time.deltaTime;

        if (knight.DistanceToPlayer() > knight.stabTriggerDistance)
            knight.Move(knight.DirToPlayer(), knight.Scaled(knight.chaseSpeedMultiplier));
        else
            knight.Brake();

        knight.spear.Aim(knight.AimDirToPlayer());
    }
}

public class KnightStab : IEnemyBehavior
{
    BossKnightEnemy knight;
    float timer, windup, recovery, afterTimer;
    bool thrustStarted;
    Vector2 lockedDir;

    public KnightStab(BossKnightEnemy knight) { this.knight = knight; }

    public bool IsFinished => timer >= windup + knight.stabThrustTime + recovery;
    public int GetPriority() => 1;

    public void Enter()
    {
        timer = 0f;
        afterTimer = 0f;
        thrustStarted = false;
        windup = knight.Scaled(knight.stabWindup);
        recovery = knight.Scaled(knight.stabRecovery);
    }

    public void Exit()
    {
        knight.spear.SetDamageActive(false);
        knight.spear.SetExtension(0f);
    }

    public void UpdateState()
    {
        timer += Time.deltaTime;

        if (timer < windup)
        {
            // Preparacion: apunta a donde ESTABA el jugador y echa la lanza hacia atras (con suavizado)
            knight.Brake();
            knight.spear.Aim(knight.AimDirToDelayedPlayer());
            knight.spear.SetExtension(Mathf.SmoothStep(0f, -knight.stabPullBack, timer / windup));
        }
        else if (timer < windup + knight.stabThrustTime)
        {
            if (!thrustStarted)
            {
                thrustStarted = true;
                lockedDir = knight.AimDirToDelayedPlayer();          // se fija con la posicion retrasada
                knight.spear.Aim(lockedDir, true);
                knight.spear.SetDamageActive(true, knight.GetComponent<EnemyStats>().Damage);
            }

            float p = (timer - windup) / knight.stabThrustTime;
            float eased = 1f - (1f - p) * (1f - p);                  // sale rapido y desacelera al final
            knight.spear.SetExtension(Mathf.Lerp(-knight.stabPullBack, 1f, eased));
            knight.Move(lockedDir, knight.stabLungeMultiplier);      // peque�o avance del cuerpo

            afterTimer -= Time.deltaTime;
            if (afterTimer <= 0f && knight.afterImages != null)
            {
                knight.afterImages.Spawn();
                afterTimer = knight.afterImageInterval;
            }
        }
        else
        {
            knight.spear.SetDamageActive(false);
            knight.Brake();
            float p = (timer - windup - knight.stabThrustTime) / recovery;
            knight.spear.SetExtension(Mathf.SmoothStep(1f, 0f, p));
        }
    }
}

public class KnightTeleport : IEnemyBehavior
{
    BossKnightEnemy knight;
    float timer;
    bool teleported;

    public KnightTeleport(BossKnightEnemy knight) { this.knight = knight; }

    public bool IsFinished => timer >= knight.teleportVanishTime + knight.teleportRecovery;
    public int GetPriority() => 0;   // obligatorio por la interfaz; no pasa por el cerebro

    public void Enter()
    {
        timer = 0f;
        teleported = false;
        knight.HardStop();
        knight.spear.SetExtension(0f);
        if (knight.afterImages != null) knight.afterImages.Spawn();   // marca el punto de salida
    }

    public void Exit() { }

    public void UpdateState()
    {
        timer += Time.deltaTime;
        knight.spear.Aim(knight.AimDirToPlayer());

        if (!teleported && timer >= knight.teleportVanishTime)
        {
            teleported = true;
            knight.TeleportAroundPlayer();
        }
    }
}
public class KnightOrbRing : IEnemyBehavior
{
    BossKnightEnemy knight;
    KnightOrb[] orbs;
    int count, launched;
    float timer, windup, interval, recovery, spin;
    Vector2 lockedTarget;
    bool targetLocked;

    public KnightOrbRing(BossKnightEnemy knight) { this.knight = knight; }

    public bool IsFinished => timer >= windup + count * interval + recovery;

    public int GetPriority() => 2;

    public void Enter()
    {

        count = Mathf.RoundToInt(knight.Scaled(knight.orbCount));
        windup = knight.Scaled(knight.orbWindup);
        interval = knight.Scaled(knight.orbLaunchInterval);
        recovery = knight.Scaled(knight.orbRecovery);


        timer = 0f; launched = 0; spin = 0f; targetLocked = false;

        if (knight.orbPrefab == null)
        {
            Debug.LogError("Falta asignar orbPrefab en el caballero");
            count = 0;
            orbs = new KnightOrb[0];
            windup = 0.01f; interval = 0f; recovery = 0.2f;
            return;   // el ataque termina enseguida en vez de trabar al jefe
        }


        int damage = Mathf.RoundToInt(knight.AttackDamage * knight.orbDamageMultiplier);
        orbs = new KnightOrb[count];
        for (int i = 0; i < count; i++)
        {
            orbs[i] = Object.Instantiate(knight.orbPrefab, knight.transform.position, Quaternion.identity);
            orbs[i].Init(knight.transform, damage);
        }
    }

    public void Exit()
    {
        knight.spear.SetExtension(0f);
        for (int i = launched; i < count; i++)
            if (orbs[i] != null) Object.Destroy(orbs[i].gameObject);
    }

    public void UpdateState()
    {
        timer += Time.deltaTime;
        spin += knight.orbSpinSpeed * Time.deltaTime;

        knight.Brake();
        knight.spear.Aim(knight.AimDirToPlayer());
        knight.spear.SetExtension(0.3f);   // lanza alzada mientras invoca

        // El anillo se expande desde el cuerpo mientras gira
        float k = Mathf.Clamp01(timer / windup);
        float radius = Mathf.Lerp(0.3f, knight.orbRingRadius, 1f - (1f - k) * (1f - k));

        for (int i = launched; i < count; i++)   // las ya lanzadas vuelan solas
        {
            if (orbs[i] == null) continue;
            float angle = (spin + i * 360f / count) * Mathf.Deg2Rad;
            orbs[i].transform.position = knight.transform.position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;
        }

        // Lanzamiento escalonado hacia el punto fijado al empezar
        while (launched < count && timer >= windup + launched * interval)
        {
            if (!targetLocked) { lockedTarget = knight.PlayerPosition; targetLocked = true; }

            if (orbs[launched] != null)
            {
                Vector2 dir = lockedTarget - (Vector2)orbs[launched].transform.position;
                orbs[launched].Launch(dir);
            }
            launched++;
        }
    }
}

public class KnightSummonClone : IEnemyBehavior
{
    BossKnightEnemy knight;
    float timer, windup, recovery;
    bool spawned;

    public KnightSummonClone(BossKnightEnemy knight) { this.knight = knight; }

    public bool IsFinished => timer >= windup + recovery;
    public int GetPriority() => 3;

    public void Enter()
    {
        timer = 0f;
        spawned = false;
        windup = knight.Scaled(knight.cloneWindup);
        recovery = knight.Scaled(knight.cloneRecovery);
        knight.Brake();
    }

    public void Exit() { knight.spear.SetExtension(0f); }

    public void UpdateState()
    {
        timer += Time.deltaTime;

        knight.Brake();
        knight.spear.Aim(knight.AimDirToPlayer());
        knight.spear.SetExtension(0.3f);

        if (!spawned && timer >= windup)
        {
            spawned = true;
            knight.SpawnClone();
        }
    }
}