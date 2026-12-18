using UnityEngine;

public class Clock : MonoBehaviour
{
    public float time;
    public GameObject loseText;

    private void Update()
    {
        time -= Time.deltaTime;
        if(time < 0)
        {
            loseText.SetActive(true);
        }
    }
}
