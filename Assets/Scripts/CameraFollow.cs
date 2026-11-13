using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float offsetMultiplier = 0.2f;
    public float speed = 5f;
    public float maxDistance = 3f;

    void LateUpdate()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePosition);
        worldPos.z = 0f;

        Vector3 diff = worldPos - player.position;
        Vector3 targetPos = player.position + (diff * offsetMultiplier);

        targetPos.z = transform.position.z;
        transform.position = Vector3.Lerp(transform.position, targetPos, speed * Time.deltaTime);
    }
}
