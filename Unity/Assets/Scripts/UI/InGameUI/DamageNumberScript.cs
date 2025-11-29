// File Created: 29/11/2025: Patrick McLaren
// This script handles the logic for the damage numbers.

// Ver 0.0.1: 29/11/2025:
// + Created

// Ver 0.0.2: 29/11/2025:
// + Damage numbers now randomly appear around the enemy

using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class DamageNumberScript : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float TextVisibilityDuration = 0.5f;
    public Vector3 offset = Vector3.zero;

    private Vector3 startPos;
    private Vector3 targetPos;

    private float visTimer;

    public void Init(int damage)
    {
        text.text = damage.ToString();
    }

    private void Start()
    {
        startPos = text.transform.position;
        visTimer = TextVisibilityDuration;
    }

    private void Update()
    {
        transform.forward = Camera.main.transform.forward;
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * (1 / TextVisibilityDuration));
        visTimer -= Time.deltaTime;
        if (visTimer <= 0.0f)
        {
            DestroyNumber();
        }
    }

    public void ResetDamageText()
    {
        text.text = "";
    }

    private void DestroyNumber()
    {
        GameObject.Destroy(gameObject);
    }
}
