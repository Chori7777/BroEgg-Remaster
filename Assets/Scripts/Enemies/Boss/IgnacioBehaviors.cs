using UnityEngine;

// Fase 1: ronda oculto entre los 2 puntos oscuros y al llegar aparece para atacar
public class IgnacioDarkHide : IEnemyBehavior
{
    IgnacioDemonBoss boss;
    float timer, duration, speed;
    Vector2 target;
    bool appeared, stealth;

    public IgnacioDarkHide(IgnacioDemonBoss boss) { this.boss = boss; }

    public bool IsFinished => appeared;
    public int GetPriority() => 0;   // no pasa por el cerebro, es el estado base

    public void Enter()
    {
        timer = 0f;
        appeared = false;
        stealth = boss.Phase < 3;   // en la fase final ya no se esconde, ataca directo
        duration = boss.Scaled(boss.hideDuration);
        speed = boss.Scaled(boss.hideSpeed);
        target = boss.NextDarkPoint();
        if (stealth) boss.Vanish();
    }

    public void Exit()
    {
        if (stealth) boss.Appear();
    }

    public void UpdateState()
    {
        timer += Time.deltaTime;
        boss.MoveToward(target, speed);

        bool arrived = Vector2.Distance(boss.transform.position, target) <= boss.arrivalDistance;
        if (timer >= duration || arrived)
        {
            appeared = true;
            if (stealth) boss.Appear();
        }
    }
}

// Fase 2: aparece y lanza una ola de llamas de izquierda a derecha que baja
public class IgnacioFlameSweep : IEnemyBehavior
{
    IgnacioDemonBoss boss;
    int count, spawned;
    float timer, interval;
    float left, right, top;

    public IgnacioFlameSweep(IgnacioDemonBoss boss) { this.boss = boss; }

    public bool IsFinished => spawned >= count && timer >= count * interval + 0.3f;
    public int GetPriority() => 10;   // ataque de relleno: sale cuando la cruz esta en cooldown

    public void Enter()
    {
        timer = 0f;
        spawned = 0;
        count = Mathf.RoundToInt(boss.Scaled(boss.flameCount));
        interval = boss.Scaled(boss.flameInterval);
        boss.GetSweepBounds(out left, out right, out top);
        boss.HardStop();
    }

    public void Exit() { }

    public void UpdateState()
    {
        timer += Time.deltaTime;
        boss.Brake();

        while (spawned < count && timer >= spawned * interval)
        {
            float t = count <= 1 ? 0f : (float)spawned / (count - 1);
            float x = Mathf.Lerp(left, right, t);
            float y = top - t * boss.flameDescend;
            boss.SpawnFlame(new Vector2(x, y));
            spawned++;
        }
    }
}

// Segunda forma: invoca un clon del jugador (solo mientras no haya otro activo)
public class IgnacioSummonClone : IEnemyBehavior
{
    IgnacioDemonBoss boss;
    float timer, windup;
    bool spawned;

    public IgnacioSummonClone(IgnacioDemonBoss boss) { this.boss = boss; }

    public bool IsFinished => spawned && timer >= windup + 0.3f;
    public int GetPriority() => boss.CanSummonClone ? 1 : 1000;   // el clon tiene la mejor prioridad cuando se puede invocar

    public void Enter()
    {
        timer = 0f;
        spawned = false;
        windup = boss.Scaled(boss.cloneWindup);
        boss.HardStop();
    }

    public void Exit() { }

    public void UpdateState()
    {
        timer += Time.deltaTime;
        boss.Brake();

        if (!spawned && timer >= windup)
        {
            spawned = true;
            boss.SpawnPlayerClone();
        }
    }
}

// Ataque extra: una cruz de proyectiles que va girando y un laser hacia el jugador
public class IgnacioCrossLaser : IEnemyBehavior
{
    IgnacioDemonBoss boss;
    float timer, windup, volleyInterval, angleBase;
    int volleys, spawned;
    bool laserFired, laserDone;
    IgnacioLaser laser;
    Vector2 laserDir;

    public IgnacioCrossLaser(IgnacioDemonBoss boss) { this.boss = boss; }

    public bool IsFinished => laserDone && spawned >= volleys && timer >= windup + volleys * volleyInterval + 0.4f;

    public int GetPriority() => boss.CanCrossLaser ? 5 : 1000;

    public void Enter()
    {
        timer = 0f;
        spawned = 0;
        laserFired = false;
        laserDone = false;

        windup = boss.Scaled(boss.crossWindup);
        volleyInterval = boss.Scaled(boss.crossVolleyInterval);
        volleys = Mathf.Max(1, Mathf.RoundToInt(boss.Scaled(boss.crossVolleys)));
        angleBase = Random.Range(0f, 360f);

        // El laser apunta al jugador al empezar (se puede esquivar moviendose de la linea)
        laserDir = ((Vector2)boss.PlayerPosition - (Vector2)boss.transform.position).normalized;
        laser = boss.SpawnLaserTelegraph(laserDir);

        boss.HardStop();
        boss.StartCrossCooldown();
    }

    public void Exit()
    {
        if (!laserFired && laser != null)
        {
            IgnacioProjectilePool.Instance.Recycle(laser);
            laser = null;
        }
    }

    public void UpdateState()
    {
        timer += Time.deltaTime;
        boss.Brake();

        if (!laserFired && timer >= windup)
        {
            laserFired = true;
            boss.FireLaser(laser, laserDir);
        }

        if (laserFired && !laserDone && timer >= windup + boss.laserActiveTime) laserDone = true;

        // La cruz gira un poquito en cada andanada para dar el efecto de rotacion
        while (spawned < volleys && timer >= windup + spawned * volleyInterval)
        {
            boss.SpawnCross(angleBase + spawned * boss.crossSpinStep, boss.crossArms);
            spawned++;
        }
    }
}
