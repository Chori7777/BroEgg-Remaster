using UnityEngine;

public class PlayerRegistrar : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerGold playerGold;
    [SerializeField] private InventaryWeapons weaponInventory;
    [SerializeField] private InventaryManager objectInventory;
    [SerializeField] private FactoryWeapon factoryWeapon;
    [SerializeField] private Transform weaponHolder; // El objeto padre donde van las armas (padre de la jerarquia)

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            Transform holder = weaponHolder != null ? weaponHolder : transform;
            GameManager.Instance.RegisterPlayer(
                playerStats,
                playerGold,
                weaponInventory,
                objectInventory,
                factoryWeapon,
                holder
            );
        }
    }
}