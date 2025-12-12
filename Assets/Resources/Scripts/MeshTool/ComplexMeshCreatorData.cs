using UnityEngine;
using UnityEditor;
public class ComplexMeshCreatorData : ScriptableObject
{
    public int quality = 0;
    public Params _params;
    public Mesh[] baseMeshes = new Mesh[0];
    public Mesh[] computedMeshes = new Mesh[0];

    
}
