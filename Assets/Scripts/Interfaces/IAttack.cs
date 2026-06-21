using UnityEngine;

// Aanvalsgedrag — implementaties bepalen of het melee of ranged is
public interface IAttack
{
    float AttackRange { get; }
    float AttackCooldown { get; }
    bool CanAttack { get; }

    void TryAttack(Vector2 direction);
}
