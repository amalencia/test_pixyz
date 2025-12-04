using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArticulationManualInput : MonoBehaviour
{
    public GameObject hand;

    private void Update()
    {
        var input = Input.GetAxis("Fingers");
        GripController gripController = hand.GetComponent<GripController>();
        gripController.gripState = GripStateForInput(input);
    }

    private static GripState GripStateForInput(float input)
    {
        if (input > 0)
        {
            return GripState.Closing;
        } else if (input < 0)
        {
            return GripState.Opening;
        } else
        {
            return GripState.Fixed;
        }
    }
}
