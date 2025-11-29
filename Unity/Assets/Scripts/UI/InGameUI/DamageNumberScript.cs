// File Created: 29/11/2025: Patrick McLaren
// This script handles the logic for the damage numbers.

// Ver 0.0.1: 29/11/2025:
// + Created

using TMPro;
using UnityEngine;

public class DamageNumberScript : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float TextVisibilityDuration = 0.5f;
    public Vector3 offset = Vector3.zero;

    private Vector3 startPos;
    private Vector3 targetPos;

    private float visTimer;

    private void Start()
    {
        startPos = text.transform.position;
        visTimer = TextVisibilityDuration;
    }

    private void Update()
    {
        text.transform.position = Vector3.Lerp(offset + transform.position, targetPos, Time.deltaTime);

        visTimer -= Time.deltaTime;
        if (visTimer <= 0.0f)
        {
            ResetDamageText();
        }
    }

    public void ResetDamageText()
    {
        text.text = "";
    }

    public void SetDamageText(int damage)
    {
        Debug.Log("Set Damage: " + damage);
        text.text = damage.ToString();

        Vector3 apply = new Vector3(Random.Range(-10.0f, 10.0f), Random.Range(-1.0f, 1.0f), Random.Range(-10.0f, 10.0f));
        targetPos = apply + offset + transform.position;

        visTimer = TextVisibilityDuration;
    }
}
