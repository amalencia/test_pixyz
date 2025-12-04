using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class GripperDemoController : MonoBehaviour
{
    public GameObject hand;

    private void Update()
    {
        var input = Input.GetAxis("BigHandVertical");
        var moveState = MoveStateForInput(input);
        var controller = hand.GetComponent<DemoInput>();
        controller.moveState = moveState;
    }

    BigHandState MoveStateForInput(float input)
    {
        if (input > 0)
        {
            return BigHandState.MovingUp;
        } else if (input < 0)
        {
            return BigHandState.MovingDown;
        } else
        {
            return BigHandState.Fixed;
        }
    }

}
