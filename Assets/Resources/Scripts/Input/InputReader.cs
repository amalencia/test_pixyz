using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "InputReader", menuName = "Game/Input Reader")]
public class InputReader : DescriptionBaseSO, GameInput.IGameplayActions, GameInput.IMenusActions, GameInput.ICheatsActions
{
    [Space]
    [SerializeField] private GameStateSO _gameStateManager;

    private GameInput _gameInput;

    //Gameplay
    public event UnityAction InteractEvent = delegate { };
    public event UnityAction SprintEvent = delegate { };
    public event UnityAction SprintEventOff = delegate { };
    public event UnityAction MouseControlCamera = delegate { };
    public event UnityAction MouseControlCameraOff = delegate { };
    public event UnityAction PauseEvent = delegate { };
    public event UnityAction<Vector2> MoveEvent = delegate { };
    public event UnityAction<Vector2, bool> RotateEvent = delegate { };
    public event UnityAction<Vector2> UpDownEvent = delegate { };

    //Dialogues

    //Menus

    //Shared Between Menus and Dialogues

    //Cheats

    /// <summary>
    /// 
    /// </summary>
    /// <param name="context"></param>
    private void OnEnable()
    {
        if(_gameInput == null)
        {
            _gameInput = new GameInput();
            _gameInput.Menus.SetCallbacks(this);
            _gameInput.Gameplay.SetCallbacks(this);
            _gameInput.Cheats.SetCallbacks(this);
        }

#if UNITY_EDITOR
        _gameInput.Cheats.Enable();
#endif
    }

    private void OnDisable()
    {
        DisableAllInputs();
    }

    private void DisableAllInputs()
    {
        _gameInput.Gameplay.Disable();
        _gameInput.Cheats.Disable();
    }

    public void EnableDialogueInput()
    {
        _gameInput.Gameplay.Disable();
        _gameInput.Menus.Enable();
    }

    public void EnableGameplayInput()
    {
        _gameInput.Menus.Disable();
        _gameInput.Gameplay.Enable();
    }

    public void EnableMenuInput()
    {
        _gameInput.Gameplay.Disable();

        _gameInput.Menus.Enable();
    }

    public void DisableAllInput()
    {
        _gameInput.Gameplay.Disable();
        _gameInput.Menus.Disable();
    }


    public void OnInteract(InputAction.CallbackContext context)
    {
        if((context.phase == InputActionPhase.Performed) && (_gameStateManager.CurrentGameState == GameState.Gameplay))
        {
            InteractEvent.Invoke();
        }
    }

    public void OnMouseControlCamera(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
            MouseControlCamera.Invoke();

        if (context.phase == InputActionPhase.Canceled)
            MouseControlCameraOff.Invoke();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveEvent.Invoke(context.ReadValue<Vector2>());
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
            PauseEvent.Invoke();   
    }

    public void OnRotateCamera(InputAction.CallbackContext context)
    {
        RotateEvent.Invoke(context.ReadValue<Vector2>(), IsDeviceMouse(context));
    }

    private bool IsDeviceMouse(InputAction.CallbackContext context) => context.control.device.name == "Mouse";

    public void OnSprint(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Performed:
                SprintEvent.Invoke();
                break;
            case InputActionPhase.Canceled:
                SprintEventOff.Invoke();
                break;
        }
    }

    public void OnUpDown(InputAction.CallbackContext context)
    {
        UpDownEvent.Invoke(context.ReadValue<Vector2>());
    }
}
