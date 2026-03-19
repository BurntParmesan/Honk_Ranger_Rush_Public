// File created: 09/03/2026:
// Author: Felix Turgeon
// Handles visual effects before and during an AOE attack
//
// Ver. 0.01: 10/03/2026: Felix Turgeon
// + added support for burst style aoe attacks
//
// Ver. 0.02: 14/03/2026: Filipe Botelho
// + added hazard spawn and option to not destoy effect if needed
//
// Ver. 0.03: 18/03/2026: Felix Turgeon
// + Fixed bug where warning indicator for falling aoes did not appear
using System.Collections;
using Unity.AppUI.UI;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using UnityEngine.VFX;
using static UnityEngine.UI.Image;

public class AOEPresentationController : MonoBehaviour
{
    public WeaponDefinition data;
    public GameObject groundWarningObject;
    public bool readyToDie = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (readyToDie)
        {
            Destroy(this.gameObject);
        }
    }

    public void SetEffect(WeaponDefinition newData, Vector3 spawnPos, bool ignorePosition = false)
    {
        data = newData;
        if (data != null && data.AOEPresentationData != null)
        {
            if(!ignorePosition) transform.position = spawnPos;
            switch (data.AOEPresentationData.WarningType)
            {
                case EAOEWarningType.None:
                    //do nothin
                    break;
                case EAOEWarningType.Burst:
                    StartCoroutine(StartBurstEffect());

                    break;
                case EAOEWarningType.Falling:
                    //start coroutine to grow or shrink the effect over time, while making the projectile fall from the sky
                    StartCoroutine(StartFallingEffect());
                    break;
            }
        }
    }

    IEnumerator StartFallingEffect()
    {
        var projector = groundWarningObject.GetComponent<DecalProjector>();
        projector.gameObject.SetActive(true);
        projector.enabled = true;
        projector.material.SetTexture("Base_Map", data.AOEPresentationData.FallingWarningTexture);
        float myTimer = 0.0f;
        GameObject fallingObjPrefab = GameObject.Instantiate(data.AOEPresentationData.fallingObjPrefab,gameObject.transform);
        yield return null; //wait a frame to let the thing instanciate itself
        Vector3 fallingObjStartPos = this.gameObject.transform.position + data.AOEPresentationData.fallingObjStartingOffset;
        fallingObjPrefab.transform.position = fallingObjStartPos;

        while ((myTimer += Time.deltaTime) <= data.attackChargeTime)
        {
            float t = myTimer / data.attackChargeTime;
            groundWarningObject.transform.localScale = new Vector3(groundWarningObject.transform.localScale.x + (data.AOEPresentationData.FallingWarningScaleOverTime * Time.deltaTime),
                groundWarningObject.transform.localScale.y + (data.AOEPresentationData.FallingWarningScaleOverTime * Time.deltaTime),
                groundWarningObject.transform.localScale.z + (data.AOEPresentationData.FallingWarningScaleOverTime * Time.deltaTime));

            //move the falling object down.
            Vector3 fallingPos = Vector3.Lerp(fallingObjStartPos, gameObject.transform.position, t);

            fallingObjPrefab.transform.position = fallingPos;
            yield return null;
        }
        projector.enabled = false;
        projector.gameObject.SetActive(false);

        Destroy(fallingObjPrefab);
        //spawn ground hazard
        var groundHazard = data.AOEPresentationData.GroundHazard;
        if (groundHazard != null)
        {
            RaycastHit raycastHit;
            if (Physics.Raycast(transform.position, Vector3.down, out raycastHit, 20f))
            {
                Vector3 offset = raycastHit.point;
                offset.y += .1f;
                var placedObject = Instantiate(groundHazard, offset, Quaternion.identity, raycastHit.collider.transform);
                placedObject.transform.rotation = Quaternion.AngleAxis(Random.Range(-360f, 360f), Vector3.up);
            }

        }
        //perform active aoe stuff here.
        float radius = data.AOERadius;
        var vfxComponent = gameObject.GetComponent<VisualEffect>();
        if (vfxComponent != null)
        {
            vfxComponent.visualEffectAsset = data.AOEPresentationData.ActiveEffect;
            myTimer = 0.0f;
            while ((myTimer += Time.deltaTime) <= data.AOEDuration)
            {
                radius += data.SizeChangePerSecond * Time.deltaTime;
                vfxComponent.SetFloat("Radius", radius);
                yield return null;
            }
        }
        
        if(data.AOEDuration>=0)
            readyToDie = true;
        yield return null;
    }

    IEnumerator StartBurstEffect()
    {
        float myTimer = 0.0f;
        float radius = data.AOERadius;
        var vfxComponent = gameObject.GetComponent<VisualEffect>();
        vfxComponent.visualEffectAsset = data.AOEPresentationData.ChargeUpEffect;
            vfxComponent.SetFloat("Duration", data.attackChargeTime);
        while ((myTimer += Time.deltaTime) <= data.attackChargeTime)
        {
            radius += data.SizeChangePerSecond * Time.deltaTime;
            vfxComponent.SetFloat("Radius", radius);
            yield return null;
        }
        //perform active aoe stuff here.
        vfxComponent.visualEffectAsset = data.AOEPresentationData.ActiveEffect;
            myTimer = 0.0f;
            while ((myTimer += Time.deltaTime) <= data.AOEDuration)
            {
                radius += data.SizeChangePerSecond * Time.deltaTime;
                vfxComponent.SetFloat("Radius", radius);
                yield return null;
            }
        if (data.AOEDuration >= 0)
            readyToDie = true;
        yield return null;
    }
}
