using UnityEngine;
using UnityEngine.UIElements;

public class EnemyMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f; // speed of patrolling
    public float path = 3f; // path length


    private Rigidbody2D rb;
    public bool isVertical;
    private int direction = 1;
    private Vector2 startPos;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;
    }


    void FixedUpdate()
    {
        if (isVertical)
        {
            rb.velocity = new Vector2(0, direction * moveSpeed);
            float traveledY = Mathf.Abs(transform.position.y - startPos.y);
            if (traveledY > path)
            {
                ChangeDirection();
            }
            SetRotation();
        }
        else
        {
            rb.velocity = new Vector2(direction * moveSpeed, 0);
            float traveledX = Mathf.Abs(transform.position.x - startPos.x);
            if (traveledX > path)
            {
                ChangeDirection();
            }
            SetRotation();
        }
    }
    private void ChangeDirection()
    {
        direction *= -1;
        startPos = transform.position;
    }


    private void SetRotation()
    {
        if (isVertical)
        {
            rb.rotation = direction > 0 ? 0f : 180f;

        }
        else
        {
            rb.rotation = direction > 0 ? -90f : 90f;
        }
    }
}
