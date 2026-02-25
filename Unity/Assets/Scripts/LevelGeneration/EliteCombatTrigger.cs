// File created: 24/02/2026
// Author: Felix Turgeon
// Controls an entrance in the elite combat room controller
// 
using UnityEngine;

public class EliteCombatTrigger : MonoBehaviour
{ 
    public BoxCollider Trigger;
    public EliteCombatRoomController parent;
    public OneWayBoxCollider OneWay;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Trigger = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetTrigger(EliteCombatRoomController newParent, Vector3 pos,Vector3 size)
    {
        parent = newParent;
        Trigger.transform.position = pos;
        Trigger.transform.position += new Vector3(0,size.y/2,0);
        Trigger.size = new Vector3(size.x,size.y, 1);
        Trigger.isTrigger = true;
        OneWay = GetComponent<OneWayBoxCollider>();
        OneWay.Reset();
    }

    void OnTriggerExit(Collider other)
    {

        if(other.gameObject.tag == "Player")
        {
            if (!OneWay.canPassThrew)
            {
                parent?.PlayerLeftTrigger(Trigger, other);

            }
        }
    }
}
