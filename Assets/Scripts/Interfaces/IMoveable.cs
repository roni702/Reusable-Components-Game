using UnityEngine;

// Bewegingsgedrag — implementaties bepalen snelheid en bewegingslogica
public interface IMoveable
{
    float MoveSpeed { get; }
    void Move(Vector2 direction);
    void Stop();
}
