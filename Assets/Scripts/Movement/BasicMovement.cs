using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
// Standaard beweging op normale snelheid via Rigidbody2D
public class BasicMovement : MonoBehaviour, IMoveable
{
    [SerializeField] private float moveSpeed = 4f;

    private Rigidbody2D _rigidbody;

    public float MoveSpeed => moveSpeed;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    public void Move(Vector2 direction)
    {
        _rigidbody.linearVelocity = direction.normalized * moveSpeed;
    }

    public void Stop()
    {
        _rigidbody.linearVelocity = Vector2.zero;
    }
}
