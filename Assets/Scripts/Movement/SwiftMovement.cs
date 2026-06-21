using UnityEngine;


// Snelle beweging — hogere standaardsnelheid dan BasicMovement (gebruikt door Archer en ranged enemies)
[RequireComponent(typeof(Rigidbody2D))]
public class SwiftMovement : MonoBehaviour, IMoveable
{
    [SerializeField] private float moveSpeed = 6f;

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
