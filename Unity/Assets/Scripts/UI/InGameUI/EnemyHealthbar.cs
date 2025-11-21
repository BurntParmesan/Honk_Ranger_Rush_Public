// File Created: 18/11/2025
// Author: Patrick McLaren
// Handles the enemy health bar

// Ver 0.0.1: 18/11/2025
// + Created

// Ver 0.0.2: 20/11/2025: Patrick McLaren
// + Added SetHealthBarVisible to control the healthbar's visibility

// Ver 0.0.3: 21/11/2025: Patrick McLaren
// + Added FixedUpdate to handle linear interpolation of the healthbar if needed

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

    public bool IsHealthBarAnimated = false;
    public float HealthBarSpeed = 0.2f;

    private float targetValue;
    
    void Start()
    {
        Debug.Log("starting healthbar");
        if (HealthBarSpeed <= 0.0f)
        {
            HealthBarSpeed = MathUtils.CompareEpsilon;
        }
    }

    void FixedUpdate()
    {
        if (IsHealthBarAnimated)
        {
            slider.value = Mathf.Lerp(slider.value, targetValue, Time.fixedDeltaTime * (1 / HealthBarSpeed));
        }
        else
        {
            slider.value = targetValue;
        }
    }
    public void SetHealthBar(float pct)
    {
        targetValue = Mathf.Clamp(pct, 0.0f, 1.0f);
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
