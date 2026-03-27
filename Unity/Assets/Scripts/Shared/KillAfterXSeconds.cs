// File created: 26/02/2026
// Author: Felix Turgeon
// Destroys the object it belong to after a set amount of time
// 
using UnityEngine;

public class KillAfterXSeconds : MonoBehaviour
{
    public float KillAfterThisManySeconds = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (KillAfterThisManySeconds > 0.0f)
        {
            KillAfterThisManySeconds -= Time.deltaTime;
            if (KillAfterThisManySeconds <= 0.0f)
            {
                Destroy(gameObject);
            }
        }
    }
}
