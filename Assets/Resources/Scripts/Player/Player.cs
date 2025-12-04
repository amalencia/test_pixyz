using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    [SerializeField] private Material highlightMaterial;
    [SerializeField] private ArticulationBody articulationBodyRoot;

    private int currentIndex = 0;
    private readonly List<ArticulationBody> joints = new List<ArticulationBody> ();
    private Material holdMaterial;
    private GameObject holdGO;

    private void Awake()
    {
        if(articulationBodyRoot == null)
        {
            Debug.LogError("No articulation root");
            enabled = false;
            return;
        }

        joints.AddRange(articulationBodyRoot.GetComponentsInChildren<ArticulationBody>());

        if(joints.Count == 0 )
        {
            Debug.LogError("No ArticulationBody components under root");
            enabled = false;
            return;
        }

        currentIndex = 0;
        LogCurrentJoint();
    }

    private void LogCurrentJoint()
    {
        if (holdGO != null && holdMaterial != null && holdGO.GetComponent<MeshRenderer>() != null)
        {
            holdGO.GetComponent<MeshRenderer>().sharedMaterial = holdMaterial;
        }

        Debug.Log($"Active Joint [{currentIndex}/{joints.Count - 1}]: {joints[currentIndex].name}");

        holdGO = joints[currentIndex].gameObject;

        if (holdGO.GetComponent<MeshRenderer>() != null)
        {
            holdMaterial = holdGO.GetComponent<MeshRenderer>().sharedMaterial;
            holdGO.GetComponent<MeshRenderer>().sharedMaterial = highlightMaterial;
        }

        GetController();
    }

    private void GetController()
    {
        var currentJoint = joints[currentIndex].gameObject;
        if(currentJoint.GetComponent<JointController>() != null)
        {

        } else if (currentJoint.GetComponent<GripFingerController>() != null)
        {

        }
    }

    public void CycleUp(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled || ctx.performed)
        {
            return;
        }

        Debug.Log("cycle up");
        currentIndex++;
        if(currentIndex > joints.Count - 1)
        {
            currentIndex = 0;
        }
        LogCurrentJoint();
        Debug.Log("cycled");
    }

    public void CycleDown(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled || ctx.performed)
        {
            return;
        }

        Debug.Log("cycle down");
        currentIndex--;
        if(currentIndex < 0)
        {
            currentIndex = joints.Count - 1; 
        }
        LogCurrentJoint();
        Debug.Log("cycled");
    }

    public void MoveUp(InputAction.CallbackContext ctx)
    {
        Debug.Log("Move Up");
    }

    public void MoveDown(InputAction.CallbackContext ctx)
    {
        Debug.Log("Move Down");
    }
}


