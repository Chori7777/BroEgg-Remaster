using System.Collections.Generic;
using ED262C;
using UnityEngine;

public class IgnacioProjectilePool : MonoBehaviour
{
    private static IgnacioProjectilePool instance;

    public static IgnacioProjectilePool Instance
    {
        get
        {
            if (instance == null)
                instance = new GameObject("IgnacioProjectilePool").AddComponent<IgnacioProjectilePool>();
            return instance;
        }
    }

    private readonly Dictionary<Component, SimpleArrayQueue<Component>> pools = new Dictionary<Component, SimpleArrayQueue<Component>>();
    private readonly Dictionary<Component, Component> ownerPrefab = new Dictionary<Component, Component>();

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    public T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        SimpleArrayQueue<Component> queue = GetQueue(prefab);

        T item;
        if (queue.Count > 0)
        {
            item = (T)queue.Dequeue();
        }
        else
        {
            item = Instantiate(prefab, transform);
            ownerPrefab[item] = prefab;
        }

        item.transform.localScale = prefab.transform.localScale;
        item.transform.SetPositionAndRotation(position, rotation);
        item.gameObject.SetActive(true);
        return item;
    }

    public void Recycle(Component item)
    {
        if (item == null) return;

        item.gameObject.SetActive(false);

        if (ownerPrefab.TryGetValue(item, out Component prefab))
            GetQueue(prefab).Enqueue(item);
        else
            Destroy(item.gameObject);
    }

    private SimpleArrayQueue<Component> GetQueue(Component prefab)
    {
        if (!pools.TryGetValue(prefab, out SimpleArrayQueue<Component> queue))
        {
            queue = new SimpleArrayQueue<Component>();
            pools[prefab] = queue;
        }
        return queue;
    }
}
