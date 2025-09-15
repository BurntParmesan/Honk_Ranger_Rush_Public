using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using MapButtonInterface;
using NUnit.Framework;
using System.Collections.Generic;

public class CombatNode : MonoBehaviour, IPulse,INodeHandler
{
    public Button combatButton;
    public Sprite disableSprite;

    //Animation Vars
    public float sizeRate = 0.1f;
    public float animationSpeed = 30f;
    public float minSize = 0.8f;
    public float maxSize = 1.3f;
    private Vector3 ogScale;
    bool coroutineRunning = false;

    List<GameObject> connectedNodes = new List<GameObject>();

    void Start()
    {
        combatButton.onClick.AddListener(OnClick);
        ogScale = transform.localScale;
    }

    private void Update()
    {
       
    }

    void OnClick()
    {
        combatButton.image.sprite = disableSprite;
        combatButton.enabled = false;
        StopPulseEffect();
        //TODO disable map view...
        //TODO Loading Screen...
        //TODO call generate combat level...
    }
    
    public void StartPulseEffect()
    {
        if (combatButton.enabled && !coroutineRunning)
        {
            StartCoroutine(PulseEffect());
        }
    }

    public void StopPulseEffect()
    {
        StopAllCoroutines();
        coroutineRunning = false;
        transform.localScale = ogScale;
    }

    public IEnumerator PulseEffect()
    {
        while (combatButton.enabled)
        {
            coroutineRunning = true;
            while (transform.localScale.x < ogScale.x * maxSize)
            {
                transform.localScale += Vector3.one * Time.deltaTime * animationSpeed * sizeRate;
                yield return null;//can switch null for new WaitForSeconds(Speed);
            }
            while (transform.localScale.x > ogScale.x * minSize)
            {
                transform.localScale -= Vector3.one * Time.deltaTime * animationSpeed * sizeRate;
                yield return null;//can switch null for new WaitForSeconds(Speed);
            }
        }
    }

    public void ConnectedNode(GameObject node)
    {
        if (!connectedNodes.Contains(node))
            connectedNodes.Add(node);
    }

    public List<GameObject> GetConnectedNodes()
    {

        return connectedNodes;
    }
}
