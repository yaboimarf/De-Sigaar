using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Lock : MonoBehaviour
{
    public int currentPosition1 = 0;
    public int currentPosition2 = 0;
    public int currentPosition3 = 0;
    public int correctPosition1;
    public int correctPosition2;
    public int correctPosition3;
    public bool correct1;
    public bool correct2;
    public bool correct3;
    public GameObject key1;
    public GameObject key2;
    public GameObject key3;
    public bool puzzleSolved;
    public GameObject GlassClock;
    public GameObject CombiLock;
    public GameObject text;

    public void RotateObject1()
    {
        key1.transform.Rotate(0f, 60f, 0f);
        currentPosition1 += 1;
        if (currentPosition1 == 6)
        {
            currentPosition1 = 0;
        }
        Debug.Log(currentPosition1);
        if (currentPosition1 == correctPosition1)
        {
            correct1 = true;
        }
        else
        {
            correct1 = false;
        }
    }
    public void RotateObject2()
    {
        key2.transform.Rotate(0f, 60f, 0f);
        currentPosition2 += 1;
        if (currentPosition2 == 6)
        {
            currentPosition2 = 0;
        }
        Debug.Log(currentPosition2);
        if (currentPosition2 == correctPosition2)
        {
            correct2 = true;
        }
        else
        {
            correct2 = false;
        }
    }
    public void RotateObject3()
    {
        key3.transform.Rotate(0f, 60f, 0f);
        currentPosition3 += 1;
        if (currentPosition3 == 6)
        {
            currentPosition3 = 0;
        }
        Debug.Log(currentPosition3);
        if (currentPosition3 == correctPosition3)
        {
            correct3 = true;
        }
        else
        {
            correct3 = false;
        }
    }

    private void Update()
    {
        if (correct1 && correct2 && correct3)
        {
            puzzleSolved = true;
        }
        Glass();
    }

    public void Glass()
    {
        if (puzzleSolved)
        {
            GlassClock.GetComponent<XRGrabInteractable>().enabled = true;
            text.SetActive(true);
            CombiLock.SetActive(false);
        }
    }
}
