// File created: 24/02/2026
// Author: Felix Turgeon
// Controls an entrance in the elite combat room controller
// 
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;

public class EliteCombatTrigger : MonoBehaviour
{ 
    public BoxCollider Trigger;
    public EliteCombatRoomController parent;
    public OneWayBoxCollider OneWay;
    public bool isExit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Trigger = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetTrigger(EliteCombatRoomController newParent, Vector3 pos, Vector3 size, bool isExit)
    {
        parent = newParent;
        Trigger.transform.position = pos;
        Trigger.transform.position += new Vector3(0, size.y/2, 0);
        Trigger.size = new Vector3(size.x, size.y, 1);
        Trigger.isTrigger = true;
        this.isExit = isExit;

        if (!isExit)
        {
            OneWay = GetComponent<OneWayBoxCollider>();
            OneWay.Reset();
        }

        //set wall here
        var SplineToFollow = GetComponent<SplineContainer>();
        SplineToFollow.Spline = new Spline();
        var startPos =  new Vector3(-(Trigger.size.x / 2), -(Trigger.size.y / 2),0);
        var stopPos = new Vector3((Trigger.size.x / 2), -(Trigger.size.y / 2),0);
        SplineToFollow.Spline.Add(new BezierKnot(startPos));
        SplineToFollow.Spline.Add(new BezierKnot(stopPos));

        //straight up stolen from the tile generator, sue me I don't care
                var mainBoundary = parent.tileData.boundaryData.First();
                

                SplineInstantiate splineInstantiateComponent = GetComponent<SplineInstantiate>();
                List<SplineInstantiate.InstantiableItem> instantiableItemList = new List<SplineInstantiate.InstantiableItem>();
                SplineInstantiate.InstantiableItem instantiableItem = new SplineInstantiate.InstantiableItem() { Prefab = mainBoundary.mainBoundaryPrefab };
                instantiableItem.Probability = 100f;
                instantiableItemList.Add(instantiableItem);
                //add interruptPrefabs and Probability
                foreach (var interrupt in mainBoundary.interruptPrefab)
                {
                    SplineInstantiate.InstantiableItem interruptInstantiableItem = new SplineInstantiate.InstantiableItem() { Prefab = interrupt };
                    interruptInstantiableItem.Probability = mainBoundary.interruptProbabilityWeight;
                    instantiableItemList.Add(interruptInstantiableItem);
                }
                splineInstantiateComponent.itemsToInstantiate= instantiableItemList.ToArray();
                
                //adjust spacing between boundary objects
                Vector3 mainBoundaryPrefabSize = new Vector3(1,1,1);
                splineInstantiateComponent.InstantiateMethod = (SplineInstantiate.Method)2;
                float spacing = System.MathF.Floor(mainBoundaryPrefabSize.x);
                spacing += 0.01f;
                if (spacing <= 0.01f)
                {
                    spacing = 1.01f;//maybe set it to 0.1
                }
                splineInstantiateComponent.MinSpacing = spacing;
        splineInstantiateComponent.enabled = false;
    }

    void OnTriggerExit(Collider other)
    {

        if(other.gameObject.tag == "Player")
        {
            if (OneWay != null)
            {
                if (!OneWay.canPassThrew)
                {
                    parent?.PlayerLeftTrigger(Trigger, other);

                }
            }
        }
    }

    public void EnableWall()
    {
        SplineInstantiate splineInstantiateComponent = GetComponent<SplineInstantiate>();
        splineInstantiateComponent.enabled = true;
        foreach (Transform child in splineInstantiateComponent.transform.GetChild(0))
        {
            GameObject.Instantiate(parent.VfxPoofPrefab, child.transform.position, Quaternion.identity);
        }
    }
}
