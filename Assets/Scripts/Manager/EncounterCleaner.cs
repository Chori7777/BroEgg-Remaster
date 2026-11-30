using UnityEngine;

// Limpieza central del combate: after images, proyectiles del jefe, clones y senuelos.
// La usan CheckpointManager al reintentar y LevelManager al morir el jefe.
public static class EncounterCleaner
{
    public static void ClearAll()
    {
        AfterImagePool.ClearAllInstances();

        DestroyAll<IgnacioFlame>();
        DestroyAll<IgnacioOrb>();
        DestroyAll<IgnacioBolt>();
        DestroyAll<IgnacioLaser>();
        DestroyAll<PlayerClone>();
    }

    private static void DestroyAll<T>() where T : Component
    {
        T[] found = Object.FindObjectsByType<T>(FindObjectsSortMode.None);
        for (int i = 0; i < found.Length; i++)
            Object.Destroy(found[i].gameObject);
    }
}
