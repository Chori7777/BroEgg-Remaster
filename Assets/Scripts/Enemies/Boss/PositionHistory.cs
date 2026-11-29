using ED262C;
using UnityEngine;

// Guarda donde estuvo el jugador para poder preguntar "donde estaba hace X segundos"
public class PositionHistory
{
    struct Sample { public float time; public Vector2 position; }

    readonly ISimpleQueue<Sample> samples = new SimpleLinkedQueue<Sample>();
    Vector2 delayed;
    bool hasDelayed;

    public void Record(Vector2 position)
    {
        samples.Enqueue(new Sample { time = Time.time, position = position });
        if (!hasDelayed) { delayed = position; hasDelayed = true; }
    }

    // Saca de la cola las muestras mas viejas que el retraso; la ultima que sale es la posicion retrasada
    public Vector2 Get(float delay)
    {
        float limit = Time.time - delay;
        while (!samples.IsEmpty && samples.Peek().time <= limit)
            delayed = samples.Dequeue().position;
        return delayed;
    }
}