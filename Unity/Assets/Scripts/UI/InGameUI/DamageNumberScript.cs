// File Created: 29/11/2025: Patrick McLaren
// This script handles the logic for the damage numbers.

// Ver 0.0.1: 29/11/2025: Patrick McLaren
// + Created

// Ver 0.0.2: 29/11/2025: Patrick McLaren
// + Damage numbers now randomly appear around the enemy

// Ver 0.0.3: 30/11/2025: Patrick McLaren
// + Damage numbers now have proper animation

using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class DamageNumberScript : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float TextVisibilityDuration = 0.5f;
    public Vector3 offset = Vector3.zero;
    public float scaleLimit = 0.02f;

    private float visTimer;
    private float halfDuration;

    public void Init(int damage, Color color)
    {
        text.text = damage.ToString();
        text.color = color;
    }

    private void Start()
    {
        visTimer = TextVisibilityDuration;
        halfDuration = TextVisibilityDuration / 2;
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        transform.forward = Camera.main.transform.forward;


        if (visTimer <= halfDuration && visTimer > 0.0f)
        {
            transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * scaleLimit, visTimer);
        }
        else
        {
            transform.localScale = Vector3.Lerp(Vector3.one * scaleLimit, Vector3.zero, visTimer);
        }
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
