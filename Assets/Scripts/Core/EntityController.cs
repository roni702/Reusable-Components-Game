using UnityEngine;

// Basis controller — koppelt IHealth, IMoveable, IAttack en IInput via inspector-slots
public abstract class EntityController : MonoBehaviour
{
    [SerializeField] protected MonoBehaviour healthComponent;
    [SerializeField] protected MonoBehaviour moveComponent;
    [SerializeField] protected MonoBehaviour attackComponent;
    [SerializeField] protected MonoBehaviour inputComponent;

    protected IHealth Health => healthComponent as IHealth;
    protected IMoveable Movement => moveComponent as IMoveable;
    protected IAttack Attack => attackComponent as IAttack;
    protected IInput InputSource => inputComponent as IInput;

    protected virtual void Awake()
    {
        ValidateComponents();
    }

    protected virtual void OnEnable()
    {
        if (Health != null)
            Health.OnDeath += HandleDeath;
    }

    protected virtual void OnDisable()
    {
        if (Health != null)
            Health.OnDeath -= HandleDeath;
    }

    protected virtual void Update()
    {
        if (Health == null || Health.IsDead) return;

        HandleMovement();
        HandleAttack();
    }

    private void HandleMovement()
    {
        if (Movement == null || InputSource == null) return;

        if (InputSource.MoveDirection != Vector2.zero)
            Movement.Move(InputSource.MoveDirection);
        else
            Movement.Stop();
    }

    private void HandleAttack()
    {
        if (Attack == null || InputSource == null) return;

        if (InputSource.AttackPressed)
            Attack.TryAttack(InputSource.AttackDirection);
    }

    protected abstract void HandleDeath();

    private void ValidateComponents()
    {
        if (healthComponent == null) Debug.LogWarning($"{name}: Missing health component.");
        if (moveComponent == null) Debug.LogWarning($"{name}: Missing move component.");
        if (attackComponent == null) Debug.LogWarning($"{name}: Missing attack component.");
        if (inputComponent == null) Debug.LogWarning($"{name}: Missing input component.");
    }
}
