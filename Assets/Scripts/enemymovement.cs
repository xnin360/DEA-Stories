using UnityEngine;

public class enemymovement : MonoBehaviour
{/*
    Rigidbody2D rb;
    [Header("Настройки")]
    public float movecpeed;
    public float path;
    public bool swich;
    private int direction;
    Vector2 startPos;
    Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;

    }


    void Update()
    {
        if(swich==true)
        {
            rb.linearVelocity = new Vector2(0, direction * movecpeed);
            float traveledY = Mathf.Abs(transform.position.y - startPos.y);
            if(traveledY>path)
            {
                direction *= -1;
                startPos = transform.position;


            }
            SetRotation();


        }
        else
        {
            rb.linearVelocity = new Vector2(direction * movecpeed,0);
            float traveledX = Mathf.Abs(transform.position.x - startPos.x);
            if (traveledX > path)
            {
                direction *= -1;
                startPos = transform.position;


            }
            SetRotation();
        }
        void SetRotation()
        {
            float angle = 0f;
            if (!swich)
            {
                angle = direction > 0 ? 90f : -90f;

            }
            else {
                angle = direction > 0 ? 180f : -180f;
            }
            rb.rotation = angle;
        }




























    }*/
}
