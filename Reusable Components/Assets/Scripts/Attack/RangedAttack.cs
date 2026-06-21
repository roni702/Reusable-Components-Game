using UnityEngine;


// Ranged aanval — spawnt een Projectile GameObject in de richting van de aanval
public class RangedAttack : MonoBehaviour, IAttack
{
    [SerializeField] private float attackRange = 8f;
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private int attackDamage = 15;
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private Color projectileColor = Color.yellow;

    private float _nextAttackTime;

    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;
    public bool CanAttack => Time.time >= _nextAttackTime;

    public void TryAttack(Vector2 direction)
    {
        if (!CanAttack || direction == Vector2.zero) return;

        SpawnProjectile(direction.normalized);
        _nextAttackTime = Time.time + attackCooldown;
    }

    private void SpawnProjectile(Vector2 direction)
    {
        var projectileObj = new GameObject("Projectile");
        projectileObj.transform.position = (Vector2)transform.position + direction * 0.6f;
        projectileObj.layer = LayerMask.NameToLayer("Projectile");

        var rb = projectileObj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = direction * projectileSpeed;

        var col = projectileObj.AddComponent<CircleCollider2D>();
        col.radius = 0.15f;
        col.isTrigger = true;

        var sr = projectileObj.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteHelper.CreateSquare(projectileColor);
        projectileObj.transform.localScale = Vector3.one * 0.3f;

        var proj = projectileObj.AddComponent<Projectile>();
        proj.Initialize(attackDamage, targetLayers);

        Destroy(projectileObj, 4f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
