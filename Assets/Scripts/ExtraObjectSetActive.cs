using UnityEngine;

public class ExtraObjectSetActive : MonoBehaviour
{
    public Puzzle1Answered puzzle1AnsweredCode;
    public GameObject text;

    private void Update()
    {
        if(puzzle1AnsweredCode.puzzle1Answered == true)
        {
            text.SetActive(true);
        }
    }
}
