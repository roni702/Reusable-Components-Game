using UnityEngine;

// Kristal dat zweeft en bij aanraking door de speler wordt opgepakt via GameManager
public class Crystal : MonoBehaviour
{
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.2f;

    private Vector3 _startPosition;

    private void Awake()
    {
        _startPosition = transform.position;
    }

    private void Update()
    {
        AnimateBob();
    }

    private void AnimateBob()
    {
        float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = _startPosition + Vector3.up * yOffset;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;

        GameManager.Instance?.OnCrystalPickup();
        Destroy(gameObject);
    }
}
