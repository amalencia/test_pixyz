using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;

[System.Serializable]
public struct Params 
{
    public void Init()
    {
        m_concavity = 1.5;
        m_alpha = 0.5;
    }

    [Tooltip("Max")]
    [Range(1,2)]
    public double m_concavity;

    [Tooltip("Min")]
    [Range(0,1)]
    public double m_alpha;
}
