using UnityEngine;

// Input-bron — kan van een speler (PlayerInput) of AI (AIModule) komen
public interface IInput
{
    Vector2 MoveDirection { get; }
    bool AttackPressed { get; }
    Vector2 AttackDirection { get; }
}
