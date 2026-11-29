using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public bool shouldLoadSavedRun;

    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerGold playerGold;
    [SerializeField] private InventaryWeapons weaponInventory;
    [SerializeField] private InventaryManager objectInventory;
    [SerializeField] private FactoryWeapon factoryWeapon;
    [SerializeField] private Transform weaponHolder;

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

    public void SaveRun(int currentRound, int currentGold)
    {
        GameSaveData data = new GameSaveData
        {
            currentRound = currentRound,
            gold = playerGold != null ? playerGold.CurrentGold : currentGold,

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

        if (playerGold != null)
        {
            playerGold.SetGold(data.gold);
        }

        if (playerStats != null)
        {
            playerStats.LoadFromSave(data);
        }

        if (weaponInventory != null && factoryWeapon != null)
        {
            weaponInventory.ClearWeapons();
            if (data.weaponIds != null)
            {
                foreach (string id in data.weaponIds)
                {
                    if (string.IsNullOrEmpty(id)) continue;

                    WeaponController weapon = factoryWeapon.CreateWeapon(id, weaponHolder.position);
                    if (weapon != null)
                    {
                        weapon.transform.SetParent(weaponHolder, false);
                        weapon.transform.localPosition = Vector3.zero;
                        weaponInventory.AddWeapon(weapon);
                    }
                }
            }
        }

       
        if (objectInventory != null && data.ownedObjectIds != null)
        {
            foreach (string objId in data.ownedObjectIds)
            {
                ObjectShopData objData = FindObjectById(objId);
                if (objData != null)
                {
                    objectInventory.TryAddSilent(objData);
                }
                else
                {
                    Debug.LogWarning("no se encontró ObjectShopData con id '{objId}' en allShopObjects.");
                }
            }

            if (playerStats != null)
            {
                playerStats.SyncObjectBonusesWithoutAdding();
            }
            objectInventory.NotifyInventoryChanged(); 
        }

        
        if (LevelManager.Instance != null && data.currentRound > 0)
        {
            LevelManager.Instance.RestoreToRound(data.currentRound);
        }
    }

    private ObjectShopData FindObjectById(string id)
    {
        if (allShopObjects == null) return null;
        foreach (var o in allShopObjects)
        {
            if (o != null && o.id == id) return o;
        }
        return null;
    }

    public void RegisterPlayer(
        PlayerStats stats,
        PlayerGold gold,
        InventaryWeapons weapons,
        InventaryManager objects,
        FactoryWeapon factory,
        Transform holder)
    {
        playerStats = stats;
        playerGold = gold;
        weaponInventory = weapons;
        objectInventory = objects;
        factoryWeapon = factory;
        weaponHolder = holder;

        if (shouldLoadSavedRun)
        {
            LoadRun();
            shouldLoadSavedRun = false;
        }
    }
}