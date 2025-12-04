using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class ManipulatorManualInput : MonoBehaviour
{
    //public GameObject telemanipulator;

    //private void Update()
    //{
    //    var telemanipulatorController = telemanipulator.GetComponent<ManipulatorController>();
    //    for (int i = 0; i < telemanipulatorController.joints.Count; i++)
    //    {
    //        var inputVal = Input.GetAxis(telemanipulatorController.joints[i].axis);
    //        if (Mathf.Abs(inputVal) > 0)
    //        {
    //            var direction = GetRotationDirection(inputVal);
    //            telemanipulatorController.RotateJoint(i, direction);
    //        }
    //    }
    //    telemanipulatorController.StopAllJointRotations();
    //}

    //private static RotationDirection GetRotationDirection(float inputVal)
    //{
    //    if (inputVal > 0)
    //    {
    //        return RotationDirection.Positive;
    //    } else if (inputVal < 0)
    //    {
    //        return RotationDirection.Negative;
    //    } else
    //    {
    //        return RotationDirection.None;
    //    }
    //}
}
