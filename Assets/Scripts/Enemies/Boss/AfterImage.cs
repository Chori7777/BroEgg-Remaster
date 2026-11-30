using UnityEngine;

public class AfterImage : MonoBehaviour
{
    [HideInInspector] public AfterImagePool pool;

    SpriteRenderer ghostRenderer;
    Color startColor;
    float fadeDuration, timer;

    void Awake()
    {
        ghostRenderer = GetComponent<SpriteRenderer>();
        if (ghostRenderer == null) ghostRenderer = gameObject.AddComponent<SpriteRenderer>();
    }

    public void Init(SpriteRenderer source, Vector3 offset, Color tint, float lifetime)
    {
        if (ghostRenderer == null) Awake();

        // Copia el aspecto exacto del origen (sprite, flip y material)
        ghostRenderer.sprite = source.sprite;
        ghostRenderer.flipX = source.flipX;
        ghostRenderer.flipY = source.flipY;
        ghostRenderer.sharedMaterial = source.sharedMaterial;

        // Misma capa de ordenamiento pero un nivel por detras para no tapar al personaje
        ghostRenderer.sortingLayerID = source.sortingLayerID;
        ghostRenderer.sortingOrder = source.sortingOrder - 1;
        ghostRenderer.color = tint;

        // Iguala posicion (mas el offset), rotacion y escala global del original
        transform.SetPositionAndRotation(source.transform.position + offset, source.transform.rotation);
        transform.localScale = source.transform.lossyScale;

        startColor = tint;
        fadeDuration = lifetime;
        timer = 0f;
    }

    void Update()
    {
        if (fadeDuration <= 0f) return;

        timer += Time.deltaTime;

        // Baja linealmente el alfa desde su valor inicial hasta 0
        Color current = startColor;
        current.a = startColor.a * (1f - timer / fadeDuration);
        ghostRenderer.color = current;

        // Al terminar su vida vuelve al pool en vez de destruirse
        if (timer >= fadeDuration)
        {
            if (pool != null) pool.Recycle(this);
            else Destroy(gameObject);
        }
    }
}
