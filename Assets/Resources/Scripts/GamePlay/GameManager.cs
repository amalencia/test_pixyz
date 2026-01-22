using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameStateSO _gameState = default;

    private void Start()
    {
        StartGame();
    }

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
            
    }

    void StartGame()
    {
        
    }
}
