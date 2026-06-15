using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    float acceleration = 6f;
    float deceleration = 5f;
    float maxSpeed = 7f;
    float turnSpeed = 220f;

    Rigidbody2D rb;
    Vector2 moveInput;
    float currentSpeed = 0f;

    // Multipliers updated by interactive environmental hazards
    private float speedMultiplier = 1f;
    private float turnMultiplier = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        float moveAmount = moveInput.y;
        float adjustedMaxSpeed = maxSpeed * speedMultiplier;

        if (moveAmount != 0)
        {
            currentSpeed += moveAmount * acceleration * Time.fixedDeltaTime;
            currentSpeed = Mathf.Clamp(currentSpeed, -adjustedMaxSpeed, adjustedMaxSpeed);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, deceleration * Time.fixedDeltaTime);
        }

        float turnAmount = -moveInput.x * (turnSpeed * turnMultiplier) * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation + turnAmount);

        rb.linearVelocity = transform.up * currentSpeed;
    }

    public void ApplyModifiers(float speedMult, float turnMult)
    {
        speedMultiplier = speedMult;
        turnMultiplier = turnMult;
    }

    public void ResetModifiers()
    {
        speedMultiplier = 1f;
        turnMultiplier = 1f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Sudden momentum penalty on solid crashes
        if (collision.gameObject.CompareTag("SolidObstacle"))
        {
            currentSpeed *= 0.15f;
        }
    }
}