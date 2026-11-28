using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Referencias de Escena")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private InventaryWeapons weaponInventory;
    [SerializeField] private InventaryManager objectInventory;

    public bool shouldLoadSavedRun;

    [Header("Catálogos para reconstruir por ID")]
    [SerializeField] private WeaponController[] allWeaponPrefabs;
    [SerializeField] private ObjectShopData[] allShopObjects;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveRun(int currentWave, int currentGold)
    {
        GameSaveData data = new GameSaveData
        {
            currentRound = currentWave,
            gold = currentGold,

            maxHealth = playerStats.MaxHealth,
            health = playerStats.Health,
            armor = playerStats.Armor,
            healthRegeneration = playerStats.HealthRegeneration,
            damage = playerStats.Damage,
            critDamage = playerStats.CritDamage,
            criticalChance = playerStats.CriticalChance,
            speed = playerStats.Speed,
            dodgeChance = playerStats.DodgeChance,
            harvesting = playerStats.Harvesting,
            curse = playerStats.Curse,

            weaponIds = weaponInventory.GetWeaponIds(),
            selectedWeaponIndex = weaponInventory.SelectedIndex
        };

        foreach (ObjectShopData obj in objectInventory.GetObjects())
        {
            data.ownedObjectIds.Add(obj.id);
        }

        SaveSystem.Save(data);
    }

    public void LoadRun()
    {
        GameSaveData data = SaveSystem.Load();
        if (data == null) return;

        // 1. Cargamos las stats guardadas (que ya incluyen las mejoras compradas)
        playerStats.LoadFromSave(data);

        // 2. Reconstruimos las armas (en el orden correcto para no sumar doble bono en PlayerStats)
        weaponInventory.ClearWeapons();
        if (data.weaponIds != null)
        {
            foreach (string id in data.weaponIds)
            {
                WeaponController prefab = FindWeaponPrefabById(id);
                if (prefab != null)
                {
                    // Instanciala como hija del contenedor de armas de tu player (igual que cuando la comprás)
                    WeaponController instance = Instantiate(prefab, weaponInventory.transform);
                    weaponInventory.AddWeapon(instance);
                }
            }
        }

        // 3. Reconstruimos los objetos pasivos (solo sincronizamos los bonos ya incluidos en data)
        foreach (string objId in data.ownedObjectIds)
        {
            ObjectShopData objData = FindObjectById(objId);
            if (objData != null)
            {
                objectInventory.TryAdd(objData);
            }
        }

        // 4. Restaurás ronda y oro en tus respectivos managers
        // waveManager.SetWave(data.currentWave);
        // goldManager.SetGold(data.gold);
    }

    private WeaponController FindWeaponPrefabById(string id)
    {
        foreach (var w in allWeaponPrefabs)
        {
            if (w != null && w.WeaponData.IdWeapon == id) return w;
        }
        return null;
    }

    private ObjectShopData FindObjectById(string id)
    {
        foreach (var o in allShopObjects)
        {
            if (o != null && o.id == id) return o;
        }
        return null;
    }

    public void RegisterPlayer(PlayerStats stats, InventaryWeapons weapons, InventaryManager objects)
    {
        playerStats = stats;
        weaponInventory = weapons;
        objectInventory = objects;

        if (shouldLoadSavedRun)
        {
            LoadRun();
            shouldLoadSavedRun = false;
        }
    }
}