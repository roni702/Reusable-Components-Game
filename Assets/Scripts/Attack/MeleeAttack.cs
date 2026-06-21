using UnityEngine;


// Melee aanval via OverlapCircle — raakt alle targets in radius tegelijk
public class MeleeAttack : MonoBehaviour, IAttack
{
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 0.8f;
    [SerializeField] private int attackDamage = 20;
    [SerializeField] private LayerMask targetLayers;

    private float _nextAttackTime;

    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;
    public bool CanAttack => Time.time >= _nextAttackTime;

    public void TryAttack(Vector2 direction)
    {
        if (!CanAttack) return;

        PerformOverlapAttack();
        _nextAttackTime = Time.time + attackCooldown;
    }

    private void PerformOverlapAttack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange, targetLayers);

        foreach (Collider2D hit in hits)
        {
            var health = hit.GetComponent<IHealth>();
            health?.TakeDamage(attackDamage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
