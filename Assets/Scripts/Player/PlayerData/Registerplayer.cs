using UnityEngine;

public class PlayerRegistrar : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private InventaryWeapons weaponInventory;
    [SerializeField] private InventaryManager objectInventory;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterPlayer(playerStats, weaponInventory, objectInventory);
        }
    }
}