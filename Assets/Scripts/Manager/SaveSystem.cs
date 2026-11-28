using UnityEngine;
using System.Collections.Generic;
using System;
using System.IO;

[Serializable]
public class GameSaveData
{
    // Progreso general
    public int currentRound;
    public int gold;

    // Estadísticas del jugador (PlayerStats)
    public int maxHealth;
    public int health;
    public int armor;
    public int healthRegeneration;
    public int damage;
    public int critDamage;
    public int criticalChance;
    public int speed;
    public int dodgeChance;
    public int harvesting;
    public int curse;

    // Inventarios (solo IDs)
    public string[] weaponIds;
    public int selectedWeaponIndex;
    public List<string> ownedObjectIds = new List<string>();
}

public static class SaveSystem
{
    private static readonly string SavePath = Path.Combine(Application.persistentDataPath, "savegame.json");

    public static void Save(GameSaveData data)
    {
        // El parámetro 'true' formatea el JSON con saltos de línea para que sea fácil de leer
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log($"Partida guardada en: {SavePath}");
    }

    public static GameSaveData Load()
    {
        if (!File.Exists(SavePath))
        {
            return null; // No hay partida guardada todavía
        }

        string json = File.ReadAllText(SavePath);
        return JsonUtility.FromJson<GameSaveData>(json);
    }

    public static void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
        }
    }
}