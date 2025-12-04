using UnityEngine;

//One finger of a gripper, driven along local Z by an ArticulationBody.
[RequireComponent(typeof(ArticulationBody))]
public class GripFingerController : MonoBehaviour
{
    [Tooltip("Local Z position when the gripper is fully closed.")]
    public float closedZ;

    private Vector3 openPosition;
    private ArticulationBody articulation;

    private void Awake()
    {
        openPosition = transform.localPosition;
        articulation = GetComponent<ArticulationBody>();

        SetLimits();
    }

    private void SetLimits()
    {
        float openTarget = ZDriveTarget(0f);
        float closedTarget = ZDriveTarget(1f);

        float min = Mathf.Min(openTarget, closedTarget);
        float max = Mathf.Max(openTarget, closedTarget);

        var drive = articulation.zDrive;
        drive.lowerLimit = min;
        drive.upperLimit = max;
        articulation.zDrive = drive;
    }

    //0 = open, 1 = closed based on current local position.
    public float CurrentGrip()
    {
        return Mathf.InverseLerp(openPosition.z, closedZ, transform.localPosition.z);
    }

    public Vector3 GetOpenPosition()
    {
        return openPosition;
    }

    //Update finger to match grip in [0,1].
    public void UpdateGrip(float grip)
    {
        grip = Mathf.Clamp01(grip);
        float targetZ = ZDriveTarget(grip);

        var drive = articulation.zDrive;
        drive.target = targetZ;
        articulation.zDrive = drive;
    }

    public void ForceOpen(Transform rootTransform)
    {
        // Snap local position and drive to "open".
        transform.localPosition = openPosition;
        UpdateGrip(0f);
    }

    private float ZDriveTarget(float grip)
    {
        float zPos = Mathf.Lerp(openPosition.z, closedZ, grip);
        float targetZ = (zPos - openPosition.z) * transform.parent.localScale.z;
        return targetZ;
    }
}