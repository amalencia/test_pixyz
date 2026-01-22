using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
public class AnchorBase<T> : DescriptionBaseSO where T : UnityEngine.Object
{
    public UnityAction OnAnchorProvided;

    [Header("Debug")]
    [ReadOnly] public bool isSet = false;

    [ReadOnly][SerializeField] public T _value;

    public T Value
    {
        get { return _value; } 
    }

    public void Provide(T value)
    {
        if(value == null)
        {
            Debug.LogError("A null value was provided to the " + this.name + "anchor");
            return;
        }

        _value = value;
        isSet = true;

        if(OnAnchorProvided != null)
        {
            OnAnchorProvided.Invoke();
        }
    }

    public void UnSet()
    {
        _value = null;
        isSet = false;
    }

    private void OnDisable()
    {
        UnSet();
    }
}
