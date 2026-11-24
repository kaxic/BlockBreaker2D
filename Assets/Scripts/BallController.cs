using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class BallController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0.1f)] private float ballSpeed = 6f;
    [SerializeField] private Vector2 initialDirection = new Vector2(0.6f, 1f);


    [Header("Paddle Reflection")]
    [SerializeField] private Collider2D paddleCollider;
    [SerializeField, Range(0f, 80f)] private float maxBounceAngle = 60f;


    private Rigidbody2D rb;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (paddleCollider == null)
        {
            Debug.LogError("BallController: PaddleのCollider2Dが未設定です。", this);
            enabled = false;
        }
    }

    private void Start()
    {
        if (!enabled)
        {
            return;
        }


        Vector2 direction = initialDirection.normalized;

        if(direction== Vector2.zero)
        {
            direction = Vector2.up;
        }


        rb.linearVelocity = direction * ballSpeed;
        Debug.Log("BALL LAUNCHED!");
    }

    private void FixedUpdate()
    {
        Vector2 velocity = rb.linearVelocity;

        if (velocity.sqrMagnitude < 0.0001f)
        {
            return;
        }

        rb.linearVelocity = velocity.normalized * ballSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider != paddleCollider)
        {
            return;
        }

        float paddleCenterX = paddleCollider.bounds.center.x;
        float paddleHalfWidth = paddleCollider.bounds.extents.x;
        float relativeX = rb.position.x - paddleCenterX;

        float hitPosition = Mathf.Clamp(relativeX / paddleHalfWidth, -1f, 1f);
        float bounceAngle = hitPosition * maxBounceAngle * Mathf.Deg2Rad;
        Vector2 bounceDirection = new Vector2(Mathf.Sin(bounceAngle), Mathf.Cos(bounceAngle));


        rb.linearVelocity = bounceDirection * ballSpeed;

        Debug.Log("PADDLE BOUNCE!");
    }
}
