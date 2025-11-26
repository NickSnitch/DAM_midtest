using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PointUI scoreUI;

    int leftScore = 0;
    int rightScore = 0;

    public void LeftScored()
    {
        leftScore++;
        scoreUI.UpdateLeftScore(leftScore);
    }

    public void RightScored()
    {
        rightScore++;
        scoreUI.UpdateRightScore(rightScore);
    }
}

