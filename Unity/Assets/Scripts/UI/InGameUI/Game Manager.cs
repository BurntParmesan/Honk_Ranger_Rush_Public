using UnityEngine;

// File Created: 12/09/2025
// Author: Daniel Azevedo
// This file will create and hold information about the player and game that will be passed from scene to scene.
// It will not be delted at any time until the game is closed.
// 
//
// Ver. 0.01: 12/09/2025: Daniel Azevedo
// +Created file testing DontDestroyOnLoad()
//
public class GameManager : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
    }
}
