using ED262C;
using UnityEngine;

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

    public Vector2 Get(float delay)
    {
        float limit = Time.time - delay;
        while (!samples.IsEmpty && samples.Peek().time <= limit)
            delayed = samples.Dequeue().position;
        return delayed;
    }
}
