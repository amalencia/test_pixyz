using UnityEngine;
using System.Collections.Generic;
using System.ComponentModel;
using NUnit.Framework.Constraints;

public enum GameState
{
    Gameplay,  //Base movement around facility
    Pause, //When paused game
    Description, //Specific Description screen
    Animation, //When following an Animation
    LocationTransition, //Transitioning between scenes or loading screens
    MenuUI, //Additional UI if needed
    Snapshot, //Engineer desires to take a snapshot of the current scene
}

public class GameStateSO : DescriptionBaseSO
{
    public GameState CurrentGameState => _currentGameState;

    [Header("Game States")]
    [SerializeField][ReadOnly] private GameState _currentGameState = default;
    [SerializeField][ReadOnly] private GameState _previousGameState = default;

    private void Start()
    {

    }

    public void UpdateGameState(GameState newGameState)
    {
        if (newGameState == CurrentGameState)
        {
            return;
        }

        _previousGameState = _currentGameState;
        _currentGameState = newGameState;
    }

    public void ResetToPreviousGameState()
    {
        if( _previousGameState == _currentGameState)
        {
            return;
        }

        GameState stateToReturnTo = _previousGameState;
        _previousGameState = _currentGameState;
        _currentGameState = stateToReturnTo;
    }

}
