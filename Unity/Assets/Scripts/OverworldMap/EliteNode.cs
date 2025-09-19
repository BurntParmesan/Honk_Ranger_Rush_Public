using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using MapButtonInterface;
using NUnit.Framework;
using System.Collections.Generic;

public class EliteNode : MonoBehaviour, IPulse,INodeHandler
{//TODO make parent node...
    public Button button;
    public Sprite eliteSprite;
    public Sprite disableSprite;
    public Sprite gooseSprite;
    public Sprite rangerSprite;
    //Animation Vars
    public float sizeRate = 0.1f;
    public float animationSpeed = 30f;
    public float minSize = 0.8f;
    public float maxSize = 1.3f;
    private Vector3 ogScale;
    bool coroutineRunning = false;
    bool isAccessible = true;
    bool isGoosed = false;
    bool isPlayerHere = false;
    List<GameObject> connectedNodes = new List<GameObject>();
    void Start()
    {
        button.onClick.AddListener(OnClick);
        ogScale = transform.localScale;
        SetAccessible(true);
    }

    private void Update()
    {
        if (isPlayerHere)
        {
            button.image.sprite = rangerSprite;
        }
        else if (isGoosed && isAccessible)
        {
            button.image.sprite = gooseSprite;
        }
        else if (isAccessible)
        {
            button.image.sprite = eliteSprite;
        }
        else
        {
            button.image.sprite = disableSprite;
        }
    }

    void OnClick()
    {
        button.enabled = false;
        SetAccessible(false);
        StopPulseEffect();
        //TODO disable map view...
        //TODO Loading Screen...
        //TODO call generate elite level...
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
        return isPlayerHere;
    }

    public void SetPlayerHere(bool playerIsHere)
    {
        isPlayerHere = playerIsHere;
    }
}
