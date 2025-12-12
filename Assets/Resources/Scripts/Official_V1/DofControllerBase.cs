using UnityEngine;
//Fixed .sln and .csproj to be Assembly-Csharp file
//Allows the files to be connected to the unity library
//Note to celebrate the insane increate of efficiency that will be implemented (12/4/25)

//Base class for anything that represents one controllable DOF
//driven by a normalized [0,1] position.
public abstract class DofControllerBase : MonoBehaviour, IActuatedDOF
{
    [Tooltip("Current normalized position [0,1]. 0 = min limit, 1 = max limit.")]
    [Range(0f, 1f)]
    [SerializeField] protected float normalizedPosition = 0f;

    [Tooltip("How fast to move normalizedPosition towards its target (units per second).")]
    [SerializeField] protected float moveSpeed = 1f;

    protected float targetNormalized;
    protected bool isMoving;

    protected virtual void Awake()
    {
        targetNormalized = normalizedPosition;
    }

    protected virtual void FixedUpdate()
    {
        if (!isMoving)
            return;

        float step = moveSpeed * Time.fixedDeltaTime;
        float next = Mathf.MoveTowards(normalizedPosition, targetNormalized, step);

        if (!Mathf.Approximately(next, normalizedPosition))
        {
            normalizedPosition = next;
            ApplyToArticulation(normalizedPosition);
        }

        if (Mathf.Approximately(normalizedPosition, targetNormalized))
            isMoving = false;
    }

    public virtual void SetNormalized(float value)
    {
        targetNormalized = Mathf.Clamp01(value);
        isMoving = true;
    }

    public virtual float GetNormalized()
    {
        return normalizedPosition;
    }

    public virtual void Stop()
    {
        isMoving = false;
    }

    protected abstract void ApplyToArticulation(float normalized);
}