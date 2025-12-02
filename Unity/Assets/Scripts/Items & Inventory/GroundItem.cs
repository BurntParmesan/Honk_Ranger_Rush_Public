// File created: 02/12/2025:
// Author: Thomas Rozon
// This script is responsible for the movement of GroundItems
//
// Ver 0.01: 02/12/2025: Thomas Rozon
// + Creation and implementation of script

using UnityEngine;

public class GroundItem : MonoBehaviour
{
    //Pickup movement
    public bool isLerp = false;
    private float startingYPos = 0.0f;
    private float pickupSpeed = 2.0f;
    private float pickupVariance = 0.5f;
    private float yIncrease = 1.0f;
    private float rotationSpeed = 75.0f;
    private float timeOffset = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingYPos = transform.position.y + yIncrease;
        timeOffset = Random.Range(0, 1000) / 1000.0f;
    }

    private void FixedUpdate()
    {
        if (isLerp)
        {
            //Sin movement and rotation for the pickup          
            Vector3 pos = GetComponentInChildren<MeshFilter>().gameObject.transform.position;
            pos.y = Mathf.Sin(pickupSpeed * (Time.time + timeOffset)) * pickupVariance + startingYPos;
            GetComponentInChildren<MeshFilter>().gameObject.transform.position = pos;

            Vector3 rot = GetComponentInChildren<MeshFilter>().gameObject.transform.rotation.eulerAngles;
            rot.y += Time.fixedDeltaTime * rotationSpeed;
            GetComponentInChildren<MeshFilter>().gameObject.transform.rotation = Quaternion.Euler(rot);
        }
    }
}
