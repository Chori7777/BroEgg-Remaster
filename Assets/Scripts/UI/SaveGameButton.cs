using UnityEngine;

public class PauseOrShopUI : MonoBehaviour
{
    // Referenciá los scripts donde guardás la ronda y el oro actual

    [SerializeField] private PlayerGold playerGold;

    public void OnSaveButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveRun(LevelManager.Instance.CurrentRound, playerGold.CurrentGold);
            Debug.Log("Partida guardada correctamente.");
        }
    }
}