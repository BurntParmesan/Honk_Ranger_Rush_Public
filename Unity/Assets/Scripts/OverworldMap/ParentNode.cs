using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using MapButtonInterface;
using NUnit.Framework;
using System.Collections.Generic;

public class ParentNode : MonoBehaviour, IPulse, INodeHandler
{
    //TODO make parent node...
    public Button button;
    public Sprite mainSprite;
    public Sprite disableSprite;
    public Sprite gooseSprite;

    //Animation Vars
    public float sizeRate = 0.1f;
    public float animationSpeed = 30f;
    public float minSize = 0.8f;
    public float maxSize = 1.3f;
    private Vector3 ogScale;
    bool coroutineRunning = false;

    List<GameObject> connectedNodes = new List<GameObject>();
    bool isAccessible = true;
    bool isGoosed = false;

    void Start()
    {
        button.onClick.AddListener(OnClick);
        ogScale = transform.localScale;
        
    }

    private void Update()
    {
        if (isGoosed)
        {
            button.image.sprite = gooseSprite;
        }
        else if (isAccessible)
        {
            button.image.sprite = mainSprite;
        }
        else
        {
            button.image.sprite = disableSprite;
        }
    }

    public virtual void OnClick()
    {
        button.enabled = false;
        isAccessible = false;
        StopPulseEffect();
        //TODO disable map view...
        //TODO Loading Screen...
        //TODO call generate level...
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
    }

    public bool IsGoosed()
    {
        return isGoosed;
    }

    public void SetGoosed(bool goosed)
    {
        isGoosed = goosed; 
    }

    public bool IsPlayerHere()
    {
        throw new System.NotImplementedException();
    }

    public void SetPlayerHere(bool playerHere)
    {
        throw new System.NotImplementedException();
    }
}
