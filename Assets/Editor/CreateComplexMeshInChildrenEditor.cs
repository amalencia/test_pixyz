using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CustomEditor(typeof(CreateComplexMeshInChildren))]
public class CreateComplexMeshInChildrenEditor : Editor
{
    private CreateComplexMeshInChildren _base;
    public override void OnInspectorGUI()
    {
        _base = (CreateComplexMeshInChildren)target;

        if(GUILayout.Button($"Add Complex Colliders to Children"))
        {
            _base.InitiateComplexCollides();
        }

        if(GUILayout.Button($"Add Articulation Bodies to Children"))
        {
            _base.InitiateArticulationBodies();
        }
    }

    public void ToDo(float value, bool boolean)
    {
        
    }
}
