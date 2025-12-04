using UnityEngine;

public enum GripState
{
    Fixed = 0,
    Opening = -1,
    Closing = 1
}

//Two-finger gripper: exposes a single grip DOF [0,1]
//and drives two GripFingerControllers.
public class GripController : MonoBehaviour, IGripper, IActuatedDOF
{
    public GameObject finger1;
    public GameObject finger2;

    private GripFingerController finger1Controller;
    private GripFingerController finger2Controller;

    [Tooltip("Current normalized grip [0,1]. 0 = open, 1 = closed.")]
    [Range(0f, 1f)]
    public float grip;

    [Tooltip("How fast the grip value moves per second.")]
    public float gripSpeed = 3f;

    [Tooltip("Jog direction. Use Fixed if you are commanding grip directly.")]
    public GripState gripState = GripState.Fixed;

    private float targetGrip;
    private bool moving;

    private void Awake()
    {
        finger1Controller = finger1.GetComponent<GripFingerController>();
        finger2Controller = finger2.GetComponent<GripFingerController>();

        targetGrip = grip;
    }

    private void FixedUpdate()
    {
        UpdateGripJog();
        UpdateFingersForGrip();
    }

    // ---------------- IGripper ----------------

    public void SetGrip(float value)
    {
        targetGrip = Mathf.Clamp01(value);
        moving = true;
        gripState = GripState.Fixed; // explicit command overrides jog
    }

    public float GetGrip()
    {
        return grip;
    }

    public void Open()
    {
        SetGrip(0f);
    }

    public void Close()
    {
        SetGrip(1f);
    }

    public void Stop()
    {
        moving = false;
        gripState = GripState.Fixed;
    }

    // ---------------- IActuatedDof (bridge) ----------------

    void IActuatedDOF.SetNormalized(float value) => SetGrip(value);
    float IActuatedDOF.GetNormalized() => GetGrip();
    void IActuatedDOF.Stop() => Stop();

    // ---------------- Helpers / legacy semantics ----------------

    public float CurrentGrip()
    {
        return (finger1Controller.CurrentGrip() + finger2Controller.CurrentGrip()) * 0.5f;
    }

    public Vector3 CurrentGraspCenter()
    {
        var localCenter = (finger1Controller.GetOpenPosition() + finger2Controller.GetOpenPosition()) * 0.5f;
        return transform.TransformPoint(localCenter);
    }

    public void ResetGripToOpen()
    {
        grip = 0f;
        targetGrip = 0f;

        finger1Controller.ForceOpen(transform);
        finger2Controller.ForceOpen(transform);

        gripState = GripState.Fixed;
        moving = false;
    }

    private void UpdateGripJog()
    {
        // Old "open/close" enum still works if you want jog behaviour.
        if (gripState != GripState.Fixed)
        {
            float delta = (float)gripState * gripSpeed * Time.fixedDeltaTime;
            targetGrip = Mathf.Clamp01(targetGrip + delta);
            moving = true;
        }

        if (!moving)
            return;

        float step = gripSpeed * Time.fixedDeltaTime;
        float next = Mathf.MoveTowards(grip, targetGrip, step);
        grip = next;

        if (Mathf.Approximately(grip, targetGrip))
            moving = false;
    }

    private void UpdateFingersForGrip()
    {
        finger1Controller.UpdateGrip(grip);
        finger2Controller.UpdateGrip(grip);
    }
}