// File Created: 26/10/2025
// Author: Michael Vogl
// Script which will check for a Game Manager. If there is none, it will inject one for debugging purposes

// Ver. 0.0.1: 26/10/2025: Michael Vogl
// +Initial implementation of script

// Ver. 0.0.2: 1/11/2025: Felix Turgeon
// +added return right after object is destroyed
using UnityEngine;

public class GameManagerInjector : MonoBehaviour
{
    public GameObject GameManagerPrefab;

    //Check to see if a Game Manager exists. If not, inject one
    private void Awake()
    {
        if (GameManager.Instance)
        {
            Destroy(this.gameObject);
            return;
        }

        Instantiate(GameManagerPrefab);

        Destroy(this.gameObject);
    }
}