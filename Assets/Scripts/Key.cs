using UnityEngine;

public class Key : MonoBehaviour
{
    public GameObject Key2;
    public bool PuzzleComplete = false;

    public void Update()
    {
        KeyRotationCheck();
    }
    public void KeyRotationCheck()
    {
        if (Key2.transform.localEulerAngles.x >= 350f)
        {
            PuzzleComplete = true;
            Debug.Log("Puzzle Complete");
        }
    }
    
}
