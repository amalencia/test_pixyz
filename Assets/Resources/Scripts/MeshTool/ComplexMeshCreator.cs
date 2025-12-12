using UnityEngine;
using System.Collections.Generic;

[ExecuteInEditMode]
public class ComplexMeshCreator : MonoBehaviour
{
    [SerializeField, HideInInspector]
    private bool _createColliders = true;

    [SerializeField, HideInInspector]
    private int _qualityLevel = -1;

    [SerializeField, HideInInspector, Tooltip("This tool is intended to be a stepping stone to more accurate collisions.  To get the msot accurate collisions, use the complex collider component and disable 'Combine Meshes Before Compute' and then align meshes as appropriate.  The expected gains from something like that is small, and should only be used if you need micro-accuracy for the collider.")]
    private bool _combineMeshesBeforeCompute = true;

    /*
     * Summary:  I need a mesh tool that is capable of a few things:
     * (1) If the object has a mesh renderer, it needs a mesh collider.  If it already has a mesh collider, it needs to remove it.  
     * (2) It needs to add a complex collider.  
     * (3) After adding the complex collider, it needs to generate the collider and add it.  
     * (4) It needs to be automated based on (A) child objects do not need to move separate from the parent, (B) the child objects DO need to move separate from the parent.
     * Soooo
     * I want to design the following off the bat:
     * (a) Create a script and Editor Script
     * (b) 
     * 
     */


    [SerializeField, HideInInspector]
    private Params _params;
    public Params Params => _params;

    [SerializeField]
    private ComplexMeshCreatorData _data;

    [SerializeField]
    private List<MeshCollider> _colliders = new List<MeshCollider>();

    public List<MeshCollider> Colliders => _colliders;

    [SerializeField, Tooltip("Applies to all child colliders")]
    private bool _isTrigger = false;
    public bool IsTrigger
    {
        set { IsTrigger = value; UpdateColliders(enabled); }
        get { return _isTrigger; }
    }

    [SerializeField, Tooltip("Applies to all child colliders")]
    private PhysicsMaterial _material = null;

    public PhysicsMaterial Material
    {
        set { _material = value; UpdateColliders(enabled); }
        get { return _material; }
    }

    private void Start()
    {

    }

    private void OnEnable()
    {
        UpdateColliders(true);
    }

    private void OnDisable()
    {
        UpdateColliders(false);
    }

    private void UpdateColliders(bool enabled)
    {
        for (int i = 0; i < _colliders.Count; i++)
        {
            if(_colliders[i] == null)
            {
                continue;
            }

            _colliders[i].isTrigger = _isTrigger;
            _colliders[i].material = _material;
            _colliders[i].convex = true;
            _colliders[i].enabled = enabled;
            if(_data != null && _data.computedMeshes.Length > i)
            {
                _colliders[i].sharedMesh = _data.computedMeshes[i];
            }
        }
    }

    private void OnDestroy()
    {
        
    }

    private void Reset()
    {
        
    }
}
