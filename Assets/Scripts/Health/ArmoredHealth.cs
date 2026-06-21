using System;
using UnityEngine;

// Gepantserde gezondheid — armor vermindert elke aanval vóór aftrek (minimaal 1 schade)
public class ArmoredHealth : MonoBehaviour, IHealth
{
    [SerializeField] private int maxHealth = 80;
    [SerializeField] private int armor = 5;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public bool IsDead => CurrentHealth <= 0;

    public event Action OnDeath;
    public event Action<int, int> OnHealthChanged;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        // Minimaal 1 schade zodat armor niet volledig blokkeert
        int reducedDamage = Mathf.Max(1, damage - armor);
        CurrentHealth = Mathf.Max(0, CurrentHealth - reducedDamage);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (IsDead)
            OnDeath?.Invoke();
    }

    public void Heal(int amount)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
}
