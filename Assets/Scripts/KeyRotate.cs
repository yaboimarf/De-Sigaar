using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class KeyRotate : MonoBehaviour
{
    public GameObject socket;
    public GameObject key;
    public GameObject rotatingKey;

    public void HotSwap()
    {
        rotatingKey.SetActive(true);
        key.SetActive(false);
        socket.SetActive(false);        
    }
}
