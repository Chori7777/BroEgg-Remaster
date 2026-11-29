using UnityEngine;

public class AfterImage : MonoBehaviour
{
    SpriteRenderer ghostRenderer;
    Color startColor;
    float fadeDuration, timer;

    public void Init(SpriteRenderer source, Vector3 offset, Color tint, float lifetime)
    {
        // Crea dinámicamente un SpriteRenderer y copia el aspecto exacto del origen

        ghostRenderer = gameObject.AddComponent<SpriteRenderer>();
        ghostRenderer.sprite = source.sprite;
        ghostRenderer.flipX = source.flipX;
        ghostRenderer.flipY = source.flipY;
        ghostRenderer.sharedMaterial = source.sharedMaterial;

        // Mantiene la misma capa de ordenamiento pero un nivel por detrás para no tapar al personaje

        ghostRenderer.sortingLayerID = source.sortingLayerID;
        ghostRenderer.sortingOrder = source.sortingOrder - 1;

        // Iguala posición (más el offset), rotación y escala global (lossyScale) del original

        transform.SetPositionAndRotation(source.transform.position + offset, source.transform.rotation);
        transform.localScale = source.transform.lossyScale;
       
        // Inicializa los valores de color y tiempo de vida

        startColor = tint;
        fadeDuration = lifetime;
        ghostRenderer.color = tint;
    }

    void Update()
    {

        // Acumula el tiempo transcurrido en cada frame
        timer += Time.deltaTime;
        Color currentColor = startColor;

        // Reduce linealmente el canal alfa (opacidad) desde su valor inicial hasta 0

        currentColor.a = startColor.a * (1f - timer / fadeDuration);
        ghostRenderer.color = currentColor;

        // Destruye el objeto una vez cumplido su tiempo de vida

        if (timer >= fadeDuration) Destroy(gameObject);
    }
}