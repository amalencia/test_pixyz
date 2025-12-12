using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using VHACD;
using VHACD.Unity;
public class CreateComplexMeshInChildren : MonoBehaviour
{
    [SerializeField] private List<GameObject> childGOList = new List<GameObject>();

    public void InitiateComplexCollides()
    {
        if(childGOList.Count == 0)
        {
            GetChildGOList();
        }

        foreach(var GO in childGOList)
        {
            var test = GO.GetComponent<ComplexCollider>();
            if (test == null)
            {
                GO.AddComponent<ComplexCollider>();
            }
        }
    }

    private void GetChildGOList()
    {
        var renderersArray = GetComponentsInChildren<MeshRenderer>();
        foreach(var renderer in renderersArray)
        {
            childGOList.Add(renderer.gameObject);
        }
    }

    public void InitiateArticulationBodies()
    {
        if(childGOList.Count == 0)
        {
            GetChildGOList();
        }

        foreach(var GO in childGOList)
        {
            var test = GO.GetComponent<ArticulationBody>();
            if (test == null)
            {
                GO.AddComponent<ArticulationBody>();
            }
        }
    }
}
