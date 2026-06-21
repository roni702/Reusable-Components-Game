using System.Collections;
using UnityEngine;

public class EnemyController : EntityController
{
    private const float DeathAnimDuration = 0.5f;

    protected override void HandleDeath()
    {
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        StartCoroutine(DestroyAfterAnimation());
    }

    private IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(DeathAnimDuration);
        Destroy(gameObject);
    }
}
