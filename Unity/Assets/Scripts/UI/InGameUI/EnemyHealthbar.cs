// File Created: 18/11/2025
// Author: Patrick McLaren
// Handles the enemy health bar

// Ver 0.0.1: 18/11/2025
// + Created

// Ver 0.0.2: 20/11/2025: Patrick McLaren
// + Added SetHealthBarVisible to control the healthbar's visibility

// Ver 0.0.3: 21/11/2025: Patrick McLaren
// + Added FixedUpdate to handle linear interpolation of the healthbar if needed

// Ver 0.0.4: 24/11/2025: Patrick McLaren
// + EnemyHealthbar now has a reference to EntityStats

using StatList;
using TMPro;
using Unity.AppUI.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthbar : MonoBehaviour
{
    public EntityStats? entityStats;
    public GameObject enemyHealthBar;
    public GameObject enemyHealthBarCanvas;
    public Slider slider;

    public bool IsHealthBarAnimated = false;
    public float HealthBarSpeed = 0.2f;

    private float targetValue;
    
    void Start()
    {
        Debug.Log("starting healthbar");
        targetValue = 1.0f;
        if (HealthBarSpeed <= 0.0f)
        {
            HealthBarSpeed = MathUtils.CompareEpsilon;
        }
    }

    void FixedUpdate()
    {
        if (entityStats != null)
        {
            targetValue = (float)(entityStats.health) / (float)(entityStats.healthMax);
            if (IsHealthBarAnimated)
            {
                if (slider.value <= targetValue + 0.01f)
                {
                    slider.value = targetValue;
                }
                else
                {                    
                    slider.value = Mathf.Lerp(slider.value, targetValue, Time.fixedDeltaTime * (1 / HealthBarSpeed));
                }
            }
            else
            {
                slider.value = targetValue;
            }
        }

        if (slider.value <= 0.0f)
        {
            SetHealthBarVisible(false);
        }
    }

    public void SetEntityStats(EntityStats stats)
    {
        entityStats = stats;
    }

    public void SetHealthBarVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }
}
