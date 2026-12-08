using UnityEngine;

public class HintSystem : MonoBehaviour
{
    public KeyRotate keyRotate;
    public Puzzle1Answered puzzle1Answered;
    public Lock Lock;

    public void Update()
    {
        if (puzzle1Answered.puzzle1Correct == true)
        {            
        }
    }
}
