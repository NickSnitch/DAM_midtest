using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleCtr : MonoBehaviour
{
    public InputAction moveTop;
    public InputAction moveDown;
    public Rigidbody2D body2D;

    public float moveSpeed = 1;
    public float slowDownMultiplier = 0.1f;

    public float minYLimit = 3;
    public float maxYLimit = -3;

    public void OnEnable()
    {
        moveTop.Enable();
        moveDown.Enable();

    }

    public void OnDisable()
    {
        moveTop.Disable();
        moveDown.Disable();
    }
    private void Update()

    {
        if (moveTop.IsPressed() || moveDown.IsPressed())
        {
            if (moveTop.IsPressed())
            {
                body2D.linearVelocityY = moveSpeed;

            }
            if (moveDown.IsPressed())
            {
                body2D.linearVelocityY = -moveSpeed;

            }
        }
        else if (body2D.linearVelocityY != 0)
        {
            body2D.linearVelocityY *= slowDownMultiplier;
            if (body2D.linearVelocityY > -0.01f && body2D.linearVelocityY < 0.01f)
            {
                body2D.linearVelocityY = 0;
            }
        }

        if (transform.position.y < minYLimit)
        {
            Vector3 position = transform.position;
            position.y = minYLimit;
            transform.position = position;
        }
        else if (transform.position.y > maxYLimit)
        {
            Vector3 position = transform.position;
            position.y = maxYLimit;
            transform.position = position;
        }

    }
}
