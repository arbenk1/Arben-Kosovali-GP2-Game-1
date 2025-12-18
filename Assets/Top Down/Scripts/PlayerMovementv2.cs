using UnityEngine;

public class PlayerMovementv2 : MonoBehaviour
{
    public float rotationSpeed = 150f;
    public float forwardSpeed = 5f;
    public float upwardSpeed = 3f;
    public float fallSpeed = -2f;

    public bool hasEnergy = true;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
    }

    void Update()
    {
        HandleRotation();
        HandleMovement();
    }

    void HandleRotation()
    {
        // Rotate left
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);

        // Rotate right
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            transform.Rotate(-Vector3.forward * rotationSpeed * Time.deltaTime);
    }

    void HandleMovement()
    {
        if (hasEnergy)
        {
            Vector2 forward = transform.right * forwardSpeed;
            
            Vector2 upward = new Vector2(0, upwardSpeed);

            rb.velocity = forward + upward;
        }
        else
        {
            rb.velocity = new Vector2(0, fallSpeed);
        }
    }
}

