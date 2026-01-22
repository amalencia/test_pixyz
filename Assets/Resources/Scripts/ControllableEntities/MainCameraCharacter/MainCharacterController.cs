using UnityEngine;
using System;
public class MainCharacterController : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader = default;
    [SerializeField] private TransformAnchor _gameplayCameraTransform = default;

    private Vector2 _inputVector;
    private float _previousSpeed;

    [NonSerialized] public bool isRunning;
    [NonSerialized] public Vector3 movementInput;
    [NonSerialized] public Vector3 movementVector;

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }


}
