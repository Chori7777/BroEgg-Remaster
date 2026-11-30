using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using static WeaponData;
[RequireComponent(typeof(WeaponFeedbackFacade))]
public class WeaponController : MonoBehaviour, IWeapon
{
    [SerializeField] private WeaponData weaponData;
    private BulletPool bulletPool;

    public event Action<int, int> OnAmmoChanged;

    private WeaponFeedbackFacade feedback;
    public WeaponData WeaponData => weaponData;

    private IWeaponBehavior behavior;
    private PlayerStats stats;
    private Collider2D playerCollider;

    private float nextFireTime = 0f;
    private int currentAmmo;
    private bool isReloading = false;

    [Header("Giro de recarga")]
    [Tooltip("Velocidad del giro en grados por segundo para que todas las armas giren lo mismo")]
    [SerializeField] private float degreesPerSecond = 720f;

    [Header("Firepoint")]
    [Tooltip("Punto desde donde salen las balas. Si queda vacio se busca un hijo llamado FirePoint y si no existe se usa la raiz del arma")]
    [SerializeField] private Transform firePoint;

    private Transform FirePoint
    {
        get
        {
            if (firePoint == null)
            {
                Transform child = transform.Find("FirePoint");
                firePoint = child != null ? child : transform;
            }
            return firePoint;
        }
    }

    private const float PassiveMultiplier = 0.5f;

    public ShootingType GetShootingType()
    {
        if (weaponData != null)
        {
            return weaponData.GetShootingType;
        }

        return ShootingType.Single;
    }
    private IWeaponBehavior CreateBehavior(ShootingType type)
    {
        switch (type)
        {
            case ShootingType.Shotgun: return new ShotgunBehavior();
            case ShootingType.Automatic: return new AutoShoot();
            default: return new SingleShootBehavior();
        }
    }

    private void Awake()
    {
        behavior = CreateBehavior(GetShootingType());
        feedback = GetComponent<WeaponFeedbackFacade>();

    }

    void Start()
    {
        stats = GetComponentInParent<PlayerStats>();
        TryInitStats();

        currentAmmo = weaponData.MagazineSize;
    }

    private void TryInitStats()
    {

        if (stats == null)
        {
            stats = GetComponentInParent<PlayerStats>();
            if (stats == null)
            {
                stats = FindFirstObjectByType<PlayerStats>();
            }
        }

        if (stats != null && playerCollider == null)
        {
            playerCollider = stats.GetComponent<Collider2D>();
        }
    }
    public void shoot()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.ControlsBlocked) return;
        if (isReloading) return;
        if (Time.time < nextFireTime) return;
        TryInitStats();

        if (currentAmmo <= 0)
        {
            StartReload();
            return;
        }

        nextFireTime = Time.time + weaponData.FireRate;
        currentAmmo--;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SoundID.Shoot);
        int damage = DamageCalculator.CalculateDamage(stats, weaponData.BaseDamage);
        behavior.Shoot(FirePoint, damage, playerCollider, bulletPool);
        if (feedback != null) feedback.OnShoot();

        OnAmmoChanged?.Invoke(currentAmmo, weaponData.MagazineSize);
    }

    public bool CanShoot => !isReloading && Time.time >= nextFireTime;

    public void PassiveShoot(Vector2 targetPosition, Vector2 targetVelocity)
    {
        if (LevelManager.Instance != null && LevelManager.Instance.ControlsBlocked) return;
        if (!CanShoot) return;
        TryInitStats();
        if (stats == null) return;

        int passiveMagazine = Mathf.Max(1, Mathf.RoundToInt(weaponData.MagazineSize * PassiveMultiplier));
        int shotsFired = weaponData.MagazineSize - currentAmmo;

        if (shotsFired >= passiveMagazine)
        {
            StartCoroutine(Reload(false));
            return;
        }

        nextFireTime = Time.time + weaponData.FireRate / PassiveMultiplier;
        currentAmmo--;

        int damage = Mathf.Max(1, Mathf.RoundToInt(DamageCalculator.CalculateDamage(stats, weaponData.BaseDamage) * PassiveMultiplier));
        behavior.ShootAtTarget(FirePoint, targetPosition, targetVelocity, damage, playerCollider, bulletPool);
    }

    public void StartReload()
    {
        if (isReloading || currentAmmo >= weaponData.MagazineSize) return;
        StartCoroutine(Reload(true));
    }

    private IEnumerator Reload(bool spin)
    {
        isReloading = true;

        float duration = weaponData.ReloadTime;
        float elapsed = 0f;

        float turns = Mathf.Max(1f, Mathf.Round(duration * degreesPerSecond / 360f));

        float direction = (transform.parent != null && transform.parent.lossyScale.y < 0f) ? -1f : 1f;
        if(AudioManager.Instance != null) AudioManager.Instance.PlaySFX(weaponData.reloadSound);
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            if (spin)
            {
                float progress = Mathf.Clamp01(elapsed / duration);
                transform.localRotation = Quaternion.Euler(0f, 0f, 360f * turns * progress * direction);
                
            }

            yield return null;
        }

        if (spin) transform.localRotation = Quaternion.identity;

        currentAmmo = weaponData.MagazineSize;
        isReloading = false;

        OnAmmoChanged?.Invoke(currentAmmo, weaponData.MagazineSize);
    }

    public Transform getTransform()
    {
        return transform;
    }

    public void SetBulletPool(BulletPool pool)
    {
        bulletPool = pool;
    }
    public WeaponController GetWeaponController()
    {
        return this;
    }
}