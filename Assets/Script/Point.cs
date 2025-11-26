using UnityEngine;

public class Point : MonoBehaviour
{
    public bool LeftPoint;
    public bool RightPoint;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.gameObject.tag == "Ball")
        {
            Ball ball = FindFirstObjectByType<Ball>();
            ball.StarterBall();

            GameManager gameManager = FindFirstObjectByType<GameManager>();

            if(LeftPoint)
            {
                gameManager.LeftScored();
            }
            else
            {
                gameManager.RightScored();
            }

        }
    }
}