using UnityEngine;


// Wisselt runtime tussen Warrior (melee) en Archer (ranged) via Tab — swaps beweging- en aanvalcomponent
public class PlayerController : EntityController
{
    [SerializeField] private MonoBehaviour altMoveComponent;
    [SerializeField] private MonoBehaviour altAttackComponent;

    private MonoBehaviour _warriorMove;
    private MonoBehaviour _warriorAttack;
    private MonoBehaviour _archerMove;
    private MonoBehaviour _archerAttack;

    public bool IsWarriorRole { get; private set; } = true;

    protected override void Awake()
    {
        base.Awake();
        CacheRoleComponents();
        SetWarriorRole();
    }

    protected override void Update()
    {
        base.Update();
        CheckRoleSwitchInput();
    }

    private void CacheRoleComponents()
    {
        _warriorMove   = moveComponent;
        _warriorAttack = attackComponent;
        _archerMove    = altMoveComponent;
        _archerAttack  = altAttackComponent;
    }

    private void CheckRoleSwitchInput()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            SwitchRole();
    }

    public void SwitchRole()
    {
        if (IsWarriorRole)
            SetArcherRole();
        else
            SetWarriorRole();
    }

    private void SetWarriorRole()
    {
        IsWarriorRole = true;
        ApplyRole(_warriorMove, _warriorAttack, _archerMove, _archerAttack);
        GameManager.Instance?.OnRoleChanged("Warrior  [Tab to switch]");
    }

    private void SetArcherRole()
    {
        IsWarriorRole = false;
        ApplyRole(_archerMove, _archerAttack, _warriorMove, _warriorAttack);
        GameManager.Instance?.OnRoleChanged("Archer  [Tab to switch]");
    }

    private void ApplyRole(MonoBehaviour enableMove, MonoBehaviour enableAttack,
                            MonoBehaviour disableMove, MonoBehaviour disableAttack)
    {
        if (enableMove != null) enableMove.enabled = true;
        if (enableAttack != null) enableAttack.enabled = true;
        if (disableMove != null) disableMove.enabled = false;
        if (disableAttack != null) disableAttack.enabled = false;

        moveComponent   = enableMove;
        attackComponent = enableAttack;
    }

    protected override void HandleDeath()
    {
        GetComponent<SpriteRenderer>().color = Color.gray;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        enabled = false;
        GameManager.Instance?.OnPlayerDeath();
    }
}
