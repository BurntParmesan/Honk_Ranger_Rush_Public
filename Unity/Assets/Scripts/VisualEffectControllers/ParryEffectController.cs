using UnityEngine;
using UnityEngine.UIElements;
// File Created: 01/11/25
// Author: Felix Turgeon
// Controls the stand in parry effect

public class ParryEffectController : MonoBehaviour
{

    private float TimeAlive = 0;
    public float EffectLength = 1.0f;
    bool active = false;
    public GameObject effectObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    public void TriggerEffect(GameObject attacker)
    {
        active = true;
        TimeAlive = 0.0f;
        transform.LookAt(attacker.transform.position);
    }
    // Update is called once per frame
    void Update()
    {
        if (active)
        {
            TimeAlive += Time.deltaTime;
            if (TimeAlive > EffectLength)
            {
                active = false;
                effectObject.GetComponent<Renderer>().sharedMaterial.SetFloat("_EffectProgress",0.0f);

            }
            else
            {
                effectObject.GetComponent<Renderer>().sharedMaterial.SetFloat("_EffectProgress", TimeAlive/ EffectLength);
            }
        }
    }
}
