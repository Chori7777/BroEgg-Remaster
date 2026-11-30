using System;
using UnityEngine;

public class Boss : Enemy
{
    public static event Action<Boss> OnBossSpawned;
    public static event Action<Boss> OnBossKilled;
    public event Action<int, int> OnHealthChanged; // actual, maxima
    public string displayName = "Jefe";

    protected virtual bool IsRealBoss => true;

    private bool dead;

    protected override void Start()
    {
        base.Start();
        if (IsRealBoss) OnBossSpawned?.Invoke(this);
    }

    public override void TakeDamage(int damage)
    {
        if (dead || !IsRealBoss) return;
        base.TakeDamage(damage);
        OnHealthChanged?.Invoke(Mathf.Max(0, stats.Health), stats.MaxHealth);
    }

    protected override void Die()
    {
        if (dead) return;
        dead = true;
        if (IsRealBoss) OnBossKilled?.Invoke(this);
        base.Die();
        if (IsRealBoss) LevelManager.Instance.OnBossDefeated();
    }

    protected override void Update()
    {
        base.Update();
    }
}