using UnityEngine;

// Leest toetsenbord en muis input — implementeert IInput zodat EntityController het kan gebruiken
public class PlayerInput : MonoBehaviour, IInput
{
    private Camera _mainCamera;

    public Vector2 MoveDirection { get; private set; }
    public bool AttackPressed { get; private set; }
    public Vector2 AttackDirection { get; private set; }

    private void Awake()
    {
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        ReadMovementInput();
        ReadAttackInput();
    }

    private void ReadMovementInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        MoveDirection = new Vector2(horizontal, vertical);
    }

    private void ReadAttackInput()
    {
        // GetButton (held) instead of GetButtonDown so execution order doesn't matter.
        // The attack cooldown in MeleeAttack/RangedAttack limits the fire rate.
        AttackPressed = Input.GetButton("Fire1") || Input.GetKey(KeyCode.Space);

        // Attack direction points from the player toward the mouse cursor
        Vector3 mouseWorld = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
        AttackDirection = ((Vector2)(mouseWorld - transform.position)).normalized;
    }
}
