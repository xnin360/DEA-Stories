using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    public InputAction playerControls;
    private Rigidbody2D rb;
    Vector2 moveDirection = Vector2.zero;
    private float _targetAngle;

    private void OnEnable()
    {
        playerControls.Enable();
    }
    private void OnDisable()
    {
        playerControls.Disable();
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveDirection = playerControls.ReadValue<Vector2>();
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePosition);
        Vector2 lookDir = worldPos - rb.position;
        _targetAngle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
    }
    private void FixedUpdate()
    {
        rb.velocity = moveDirection.normalized * moveSpeed;
        rb.MoveRotation(_targetAngle);
    }
}
