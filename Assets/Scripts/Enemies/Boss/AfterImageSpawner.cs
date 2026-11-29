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

    // Una copia de cada sprite, desplazamiento respecto a la posición actual del personaje papu
    public void Spawn(Vector3 offset = default)
    {
        for (int i = 0; i < sources.Length; i++)
        {
            // Crea un GameObject vacío, le adjunta el componente AfterImage y lo inicializa
            // creamos un script de AfterImage para cada sprite que queremos que tenga estela, y lo inicializamos con el sprite correspondiente, para no juntar mucho codigo
            if (sources[i] == null || !sources[i].enabled || sources[i].sprite == null) continue;
            new GameObject("AfterImage").AddComponent<AfterImage>().Init(sources[i], offset, tint, lifetime);
        }
    }

    // Estela entre dos puntos. Se llama con el jefe ya en "to"
    public void SpawnTrail(Vector3 startPosition, Vector3 endPosition, int trailCount)
    {
        if (Vector3.Distance(startPosition, endPosition) < 0.1f) return;
        for (int i = 0; i < trailCount; i++)
        {
            float progress = i / (float)trailCount;
            // Calcula el porcentaje de avance (0 = origen, acercándose a 1 = destino)
            Vector3 relativeOffset = Vector3.Lerp(startPosition, endPosition, progress) - endPosition;
            Spawn(relativeOffset);
        }
    }
}