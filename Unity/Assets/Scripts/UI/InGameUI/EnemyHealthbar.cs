// File Created: 18/11/2025
// Author: Patrick McLaren
// Handles the enemy health bar

// Ver 0.0.1: 18/11/2025
// + Created

// Ver 0.0.2: 20/11/2025: Patrick McLaren
// + Added SetHealthBarVisible to control the healthbar's visibility

using TMPro;
using Unity.AppUI.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthbar : MonoBehaviour
{
    public GameObject enemyHealthBar;
    public GameObject enemyHealthBarCanvas;
    public Slider slider;
    
    void Start()
    {
        Debug.Log("starting healthbar");
    }
    public void SetHealthBar(float pct)
    {
        slider.value = Mathf.Clamp(pct, 0.0f, 1.0f);
        if (pct <= 0.0f)
        {
            SetHealthBarVisible(false);
        }
    }

    public void SetHealthBarVisible(bool visible)
    {
        Debug.Log("enabled = " + visible);
        gameObject.SetActive(visible);
    }
}
