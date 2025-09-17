using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using MapButtonInterface;
using NUnit.Framework;
using System.Collections.Generic;

public class GooseNode : MonoBehaviour, IPulse,INodeHandler
{
    public Button button;
    public Sprite gooseSprite;
    public Sprite disableSprite;

    //Animation Vars
    public float sizeRate = 0.1f;
    public float animationSpeed = 30f;
    public float minSize = 0.8f;
    public float maxSize = 1.3f;
    private Vector3 ogScale;
    bool coroutineRunning = false;

    List<GameObject> connectedNodes = new List<GameObject>();
    private bool isAccessible;

    void Start()
    {
        button.onClick.AddListener(OnClick);
        ogScale = transform.localScale;
        SetAccessible(true);
    }

    private void Update()
    {
       
    }

    void OnClick()
    {
        button.enabled = false;
        SetAccessible(false);
        StopPulseEffect();
        //TODO disable map view...
        //TODO Loading Screen...
        //TODO call generate regenerateMap level...
    }
    
    public void StartPulseEffect()
    {
        if (button.enabled && !coroutineRunning)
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
        while (button.enabled)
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

    public bool IsAccessible()
    {
        return isAccessible;
    }

    public void SetAccessible(bool accessible)
    {
        isAccessible = accessible;
        if (isAccessible)
        {
            button.image.sprite = gooseSprite;
        }
        else
        {
            button.image.sprite = disableSprite;
        }
    }

    public bool IsGoosed()
    {
        throw new System.NotImplementedException();
    }

    public void SetGoosed(bool goosed)
    {
        throw new System.NotImplementedException();
    }
}
