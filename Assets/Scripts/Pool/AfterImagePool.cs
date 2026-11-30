using ED262C;
using UnityEngine;

public class AfterImagePool : MonoBehaviour
{
    private static AfterImagePool instance;

    public static AfterImagePool Instance
    {
        get
        {
            if (instance == null)
                instance = new GameObject("AfterImagePool").AddComponent<AfterImagePool>();
            return instance;
        }
    }

    [SerializeField] private int initialSize = 30;

    private readonly SimpleArrayQueue<AfterImage> pool = new SimpleArrayQueue<AfterImage>();

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Start()
    {
        for (int i = 0; i < initialSize; i++)
            pool.Enqueue(CreateNew());
    }

    private AfterImage CreateNew()
    {
        GameObject go = new GameObject("AfterImage");
        go.transform.SetParent(transform);
        go.AddComponent<SpriteRenderer>();
        AfterImage image = go.AddComponent<AfterImage>();
        image.pool = this;
        go.SetActive(false);
        return image;
    }

    public void Spawn(SpriteRenderer source, Vector3 offset, Color tint, float lifetime)
    {
        if (source == null || source.sprite == null) return;

        AfterImage image = pool.Count > 0 ? pool.Dequeue() : CreateNew();
        image.gameObject.SetActive(true);
        image.Init(source, offset, tint, lifetime);
    }

    public void Recycle(AfterImage image)
    {
        if (image == null) return;
        image.gameObject.SetActive(false);
        pool.Enqueue(image);
    }

    public void ClearAll()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            AfterImage image = transform.GetChild(i).GetComponent<AfterImage>();
            if (image != null && image.gameObject.activeSelf) Recycle(image);
        }
    }

    public static void ClearAllInstances()
    {
        if (instance != null) instance.ClearAll();
    }
}
