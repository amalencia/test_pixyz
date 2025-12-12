using UnityEngine;

//Single rotary articulation DOF mapped to a normalized [0,1] angle.
[RequireComponent(typeof(ArticulationBody))]
public class JointController : DofControllerBase
{
    [Tooltip("Angle in degrees for normalized = 0.")]
    [SerializeField] private float minAngleDeg = 0f;

    [Tooltip("Angle in degrees for normalized = 1.")]
    [SerializeField] private float maxAngleDeg = 90f;

    private ArticulationBody articulation;

    protected override void Awake()
    {
        base.Awake();

        articulation = GetComponent<ArticulationBody>();

        // Initialize normalizedPosition from current joint angle.
        float currentDeg = Mathf.Rad2Deg * articulation.jointPosition[0];
        normalizedPosition = Mathf.InverseLerp(minAngleDeg, maxAngleDeg, currentDeg);
        targetNormalized = normalizedPosition;

        ApplyToArticulation(normalizedPosition);
    }

    protected override void ApplyToArticulation(float normalized)
    {
        float targetDeg = Mathf.Lerp(minAngleDeg, maxAngleDeg, normalized);
        var drive = articulation.xDrive;
        drive.target = targetDeg;
        articulation.xDrive = drive;
    }

    private void ApplyArticulate(float normalized)
    {
        
    }
}