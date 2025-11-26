using UnityEngine;

public class Ball : MonoBehaviour
{
   

    public Vector2 startingSpeed;
    public float speed = 3;
    public Rigidbody2D body2D;

    private void Start()
    {
        StarterBall();
    }
    public void StarterBall()
    {
        transform.position = Vector3.zero;

        float directionX = 1;
        if (Random.value > 0.5f)
        {
            directionX = -1;
        }

        float directionY = 1;
        if (Random.value > 0.5f)
        {
            directionY = -1;
        }

        Vector2 startingSpeed = new Vector2(speed * directionX, speed * directionY);
        body2D.linearVelocity = startingSpeed;
    }

}
