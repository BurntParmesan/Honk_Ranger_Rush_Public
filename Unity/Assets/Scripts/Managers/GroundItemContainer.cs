// File created: 4/12/2025:
// Author: Thomas Rozon
// This script holds the instance of the GroundItemContainer
//
// Ver 0.01: 4/12/2025: Thomas Rozon
// + Creation and implementation of script

using UnityEngine;

public class GroundItemContainer : MonoBehaviour
{
    public static GroundItemContainer Instance { get; private set; }

    private void OnEnable()
    {
        //Set this instance of the GameManager as the primary
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
}
