using System;

// Gezondheidsgedrag — implementaties bepalen zelf hoe schade verwerkt wordt
public interface IHealth
{
    int CurrentHealth { get; }
    int MaxHealth { get; }
    bool IsDead { get; }

    event Action OnDeath;
    event Action<int, int> OnHealthChanged; // (huidig, maximum)

    void TakeDamage(int damage);
    void Heal(int amount);
}
