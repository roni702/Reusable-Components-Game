using UnityEngine;

// Camera volgt de speler met Lerp en houdt de positie binnen de level-grenzen
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector2 boundsMin = new Vector2(-13f, -8.5f);
    [SerializeField] private Vector2 boundsMax = new Vector2(13f, 8.5f);

    private Transform _target;

    private void Start()
    {
        if (GameManager.Instance?.Player != null)
            _target = GameManager.Instance.Player.transform;
    }

    private void LateUpdate()
    {
        if (_target == null) return;
        SmoothFollowTarget();
    }

    private void SmoothFollowTarget()
    {
        float clampedX = Mathf.Clamp(_target.position.x, boundsMin.x, boundsMax.x);
        float clampedY = Mathf.Clamp(_target.position.y, boundsMin.y, boundsMax.y);
        var targetPos = new Vector3(clampedX, clampedY, transform.position.z);

        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }
}
