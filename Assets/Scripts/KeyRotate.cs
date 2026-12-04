using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class KeyRotate : MonoBehaviour
{
    public HoverTest hovertest;
    public GameObject GameObject;
    public bool hingeJointActive = false;

    
    private void Update()
    { 
        if (hovertest.sendSignal)
        {
            if(hingeJointActive == false)
            {
                hingeJointActive = true;
                HingeJointSettings();
            }
        }
    }
    public void HingeJointSettings()
    {
        gameObject.GetComponent<XRGrabInteractable>().movementType = XRBaseInteractable.MovementType.VelocityTracking;
        GameObject.AddComponent<HingeJoint>();
        HingeJoint hinge = GameObject.GetComponent<HingeJoint>();

        hinge.useLimits = true;

        JointLimits limits = hinge.limits;
        limits.min = 0f;
        limits.max = 90f;

        hinge.limits = limits;
    }    
}
