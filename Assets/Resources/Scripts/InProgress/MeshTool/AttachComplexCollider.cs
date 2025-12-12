using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.Collections.Generic;
using VHACD.Unity;
/// <summary>
/// The purpose of this script is to be attached to a parent object and then give the user to the
/// 
/// The purpose of this script is to be attached to a parent object and then give the user the ability to create Complex Colliders on every child object that has a mesh renderer.  This means attaching to every child object (a) the complex collider (easy), (b) generate the complex collider and attach (hard).  
/// 
/// The user needs to be able to determine the following:
/// (a) Whether each collider needs to be separate or not.  This is important if there is movement in a child object.  But if the object is wholly stationary (walls, flooring, no rotation), it's completely acceptable for an easier solution.  
/// (b) Can I create names of the particular meshes being used?  maybe
/// (c)
/// </summary>
public class AttachComplexCollider : MonoBehaviour
{
    public List<MeshRenderer> childRenderers = new List<MeshRenderer>();
    public List<GameObject> childGOs = new List<GameObject>();
    [SerializeField] private bool separateColliders;

    public void AttachToChildren()
    {

    }

    private void InitializeList()
    {
        var childRendsArr = GetComponentsInChildren<MeshRenderer>();
        foreach(var rend in childRendsArr)
        {
            childRenderers.Add(rend);
        }

        foreach(var rend in childRenderers)
        {
            childGOs.Add(rend.gameObject);
        }
    }

    private void CleanChildren()
    {
        foreach(var go in childGOs)
        {
            if(go.GetComponent<MeshRenderer>() == null)
            {
                childGOs.Remove(go);
            }

            if(go.GetComponent<MeshCollider>() != null)
            {
                Destroy(go.GetComponent<MeshCollider>());
            }
        }

        if(separateColliders)
        {
            foreach(var go in childGOs)
            {
                go.AddComponent<ComplexCollider>();

                var cmplxCldr = go.GetComponent<ComplexCollider>();

                /*
                 * I need help creating a tool.  
                 * 
                 * The vision of this tool is to be able to do the following:
                 * 1) Attach the script to a game object
                 * 2) When attaching the script to the game object, allow the user to decide how to create complex colliders for object and children
                 * 3) 
                 * 
                 * 
                 * 
                 */
            }
        }
    }
}
