using UnityEngine;

public static class EncounterCleaner
{
    public static void ClearAll()
    {
        AfterImagePool.ClearAllInstances();

        RecycleAll<IgnacioFlame>();
        RecycleAll<IgnacioOrb>();
        RecycleAll<IgnacioBolt>();
        RecycleAll<IgnacioLaser>();
        DestroyAll<PlayerClone>();
    }

    private static void RecycleAll<T>() where T : Component
    {
        T[] found = Object.FindObjectsByType<T>(FindObjectsSortMode.None);
        for (int i = 0; i < found.Length; i++)
            IgnacioProjectilePool.Instance.Recycle(found[i]);
    }

    private static void DestroyAll<T>() where T : Component
    {
        T[] found = Object.FindObjectsByType<T>(FindObjectsSortMode.None);
        for (int i = 0; i < found.Length; i++)
            Object.Destroy(found[i].gameObject);
    }
}
