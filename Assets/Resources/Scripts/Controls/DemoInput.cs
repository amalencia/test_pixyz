using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum BigHandState { Fixed = 0, MovingUp = 1, MovingDown = -1 }

public class DemoInput : MonoBehaviour
{
    public BigHandState moveState = BigHandState.Fixed;
    public float speed = 1f;

    private void FixedUpdate()
    {
        if (moveState != BigHandState.Fixed)
        {
            var articulation = GetComponent<ArticulationBody>();
            var xDrivePosition = articulation.jointPosition[0];
            Debug.Log($"xDrivePosition is {xDrivePosition}");

            var targetPosition = xDrivePosition + -(float)moveState * Time.fixedDeltaTime;

            var drive = articulation.xDrive;
            drive.target = targetPosition;
            articulation.xDrive = drive;
        }
    }
}
