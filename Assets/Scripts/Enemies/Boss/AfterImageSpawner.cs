using UnityEngine;

public class AfterImageSpawner : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] sources;
    [SerializeField] private Color tint = new Color(1f, 0.3f, 0.3f, 0.6f);
    [SerializeField] private float lifetime = 0.35f;

    void Awake()
    {
        if (sources == null || sources.Length == 0)
            sources = GetComponentsInChildren<SpriteRenderer>();
    }

    public void Spawn(Vector3 offset = default)
    {
        for (int i = 0; i < sources.Length; i++)
        {
            if (sources[i] == null || !sources[i].enabled || sources[i].sprite == null) continue;
            AfterImagePool.Instance.Spawn(sources[i], offset, tint, lifetime);
        }
    }

    public void SpawnTrail(Vector3 startPosition, Vector3 endPosition, int trailCount)
    {
        if (Vector3.Distance(startPosition, endPosition) < 0.1f) return;
        for (int i = 0; i < trailCount; i++)
        {
            float progress = i / (float)trailCount;
            Vector3 relativeOffset = Vector3.Lerp(startPosition, endPosition, progress) - endPosition;
            Spawn(relativeOffset);
        }
    }
}
