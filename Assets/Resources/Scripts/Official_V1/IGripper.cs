using UnityEngine;

public interface IGripper
{
    //Set grip value, 0 = open, 1 = closed.
    void SetGrip(float value);

    float GetGrip();

    void Open();
    void Close();
    void Stop();
}