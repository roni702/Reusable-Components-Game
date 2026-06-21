using UnityEngine;

/// <summary>
/// Fired by RangedAttack. Travels in a straight line and damages the first
/// valid target it collides with, then destroys itself.
/// </summary>
public class Projectile : MonoBehaviour
{
    private int _damage;
    private LayerMask _targetLayers;

    public void Initialize(int damage, LayerMask targetLayers)
    {
        _damage = damage;
        _targetLayers = targetLayers;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Projectile")) return;

        bool isValidTarget = (_targetLayers.value & (1 << other.gameObject.layer)) != 0;

        if (isValidTarget)
        {
            var health = other.GetComponent<IHealth>();
            health?.TakeDamage(_damage);
        }

        Destroy(gameObject);
    }
}
