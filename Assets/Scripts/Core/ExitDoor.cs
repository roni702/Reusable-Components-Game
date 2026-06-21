using UnityEngine;


// Uitgang — blijft geblokkeerd totdat Unlock() wordt aangeroepen door GameManager
public class ExitDoor : MonoBehaviour
{
    [SerializeField] private Color lockedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
    [SerializeField] private Color unlockedColor = Color.green;

    private SpriteRenderer _spriteRenderer;
    private BoxCollider2D _collider;
    private bool _isUnlocked;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _collider = GetComponent<BoxCollider2D>();
        _spriteRenderer.color = lockedColor;
    }

    public void Unlock()
    {
        _isUnlocked = true;
        _spriteRenderer.color = unlockedColor;
        _collider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isUnlocked) return;
        if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;

        GameManager.Instance?.OnPlayerReachExit();
    }
}
