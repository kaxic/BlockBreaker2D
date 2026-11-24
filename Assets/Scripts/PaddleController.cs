using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PaddleController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float horizontalLimit = 7.4f;

    private Rigidbody2D rb;
    private float horizontalInput = 0f;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            horizontalInput = 0f;
            return;
        }


        bool moveLeft = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
        bool moveRight = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;

        horizontalInput = (moveRight ? 1f : 0f) - (moveLeft ? 1f : 0f);
    }

    private void FixedUpdate()
    {
        float moveAmount = horizontalInput * moveSpeed * Time.fixedDeltaTime;

        Vector2 nextPosition = rb.position;
        nextPosition.x += moveAmount;
        nextPosition.x = Mathf.Clamp(nextPosition.x, -horizontalLimit, horizontalLimit);

        rb.MovePosition(nextPosition);
    }
}
