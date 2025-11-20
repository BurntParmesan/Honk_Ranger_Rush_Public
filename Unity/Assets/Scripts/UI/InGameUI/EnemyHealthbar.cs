// File Created: 18/11/2025
// Author: Patrick McLaren
// Handles the enemy health bar

// Ver 0.0.1: 18/11/2025
// + Created

using TMPro;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthbar : MonoBehaviour
{
    public Slider slider;
    
    public void SetHealthBar(float pct)
    {
        slider.value = Mathf.Clamp(pct, 0.0f, 1.0f);
        if (pct <= 0.0f)
        {
            Destroy(gameObject);
        }
    }
}
