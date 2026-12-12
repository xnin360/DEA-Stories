using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    [SerializeField] float offsetMultiplier = 0.2f;
    [SerializeField] float maxDistance = 3f;
    [SerializeField] private float smoothTime = 0.12f;
    private Vector3 _velocity = Vector3.zero;

    void LateUpdate()
    {
        if (player == null) return;
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePosition);
        worldPos.z = 0f;

        Vector3 diff = Vector3.ClampMagnitude((worldPos - player.position) * offsetMultiplier, maxDistance);
        Vector3 targetPos = player.position + diff;
        targetPos.z = transform.position.z;

        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref _velocity, smoothTime);
    }
}
