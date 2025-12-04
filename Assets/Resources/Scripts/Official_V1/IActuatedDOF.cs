using UnityEngine;

public interface IActuatedDOF
{
    // Command the DOF to a normalized position in [0,1].
    // 0 = min (fully open / retracted), 1 = max (closed / extended).
    void SetNormalized(float value);

    //Current commanded normalized position in [0,1].
    float GetNormalized();

    //Stop any active motion / jog.
    void Stop();
}