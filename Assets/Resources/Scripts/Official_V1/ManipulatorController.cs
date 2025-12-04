using UnityEngine;
using System.Collections.Generic;

public class ManipulatorController : MonoBehaviour
{
    [System.Serializable]
    public struct Joint
    {
        public string name;

        [Tooltip("Component that implements IActuatedDof (e.g. JointController, GripController).")]
        public MonoBehaviour controller;
    }

    public List<Joint> joints = new List<Joint>();

    private IActuatedDOF GetDof(int index)
    {
        if (index < 0 || index >= joints.Count)
            return null;

        return joints[index].controller as IActuatedDOF;
    }

    /// <summary>
    /// Set a joint directly to a normalized position [0,1].
    /// </summary>
    public void SetJoint(int index, float normalized)
    {
        GetDof(index)?.SetNormalized(normalized);
    }

    /// <summary>
    /// Jog a joint by deltaNormalized (can be positive or negative).
    /// </summary>
    public void JogJoint(int index, float deltaNormalized)
    {
        var dof = GetDof(index);
        if (dof == null)
            return;

        float current = dof.GetNormalized();
        float target = Mathf.Clamp01(current + deltaNormalized);
        dof.SetNormalized(target);
    }

    public void StopJoint(int index)
    {
        GetDof(index)?.Stop();
    }

    public void StopAllJoints()
    {
        for (int i = 0; i < joints.Count; i++)
        {
            GetDof(i)?.Stop();
        }
    }

    public void Pointer()
    {
        
    }
}