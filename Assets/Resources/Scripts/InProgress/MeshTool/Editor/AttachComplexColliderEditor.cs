using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using VHACD.Unity;

[CustomEditor(typeof(AttachComplexCollider))]
public class AttachComplexColliderEditor : Editor
{
    private AttachComplexCollider _base;

    private SerializedProperty _parameters;
    private SerializedProperty _data;

    private string[] _qualityNames = { "Low", "Medium", "High", "Insane", "Custom" };

    public override void OnInspectorGUI()
    {

    }

    public void TestMethod()
    {
        ///Summary:
        //To Display parameters necessary for successful completion

        Debug.Log("Working");
        for(int i = 0; i < _qualityNames.Length; i++)
        {
            var quality = _qualityNames[i];

            if(quality == _qualityNames[i])
            {
                Debug.Log("testing123");
                break;
            }
            else
            {
                Debug.Log("amazing how not being pushed can result in complacency");
                
                continue;
            }
        }
    }

    private bool BoolTest()
    {
        if(_base != null)
        {
            Debug.Log("noFmly, all gone, " +
                "");
            return true;
        } else
        {
            return false;
        }
    }
}
