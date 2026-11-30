using UnityEngine;

public class AfterImageSpawner : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] sources;   // vacio = todos los sprites del jefe y la lanza
    [SerializeField] private Color tint = new Color(1f, 0.3f, 0.3f, 0.6f);
    [SerializeField] private float lifetime = 0.35f;

    void Awake()
    {
        // Si no se asignaron sprites manualmente en el Inspector, busca todos los del objeto y sus hijos 
        if (sources == null || sources.Length == 0)
            sources = GetComponentsInChildren<SpriteRenderer>();
    }

    // Una copia de cada sprite, desplazamiento respecto a la posici�n actual del personaje papu
    public void Spawn(Vector3 offset = default)
    {
        for (int i = 0; i < sources.Length; i++)
        {
            // Pide la after image al pool global: no se instancia ni se destruye todo el rato
            if (sources[i] == null || !sources[i].enabled || sources[i].sprite == null) continue;
            AfterImagePool.Instance.Spawn(sources[i], offset, tint, lifetime);
        }
    }

    // Estela entre dos puntos. Se llama con el jefe ya en "to"
    public void SpawnTrail(Vector3 startPosition, Vector3 endPosition, int trailCount)
    {
        if (Vector3.Distance(startPosition, endPosition) < 0.1f) return;
        for (int i = 0; i < trailCount; i++)
        {
            float progress = i / (float)trailCount;
            // Calcula el porcentaje de avance (0 = origen, acerc�ndose a 1 = destino)
            Vector3 relativeOffset = Vector3.Lerp(startPosition, endPosition, progress) - endPosition;
            Spawn(relativeOffset);
        }
    }
}