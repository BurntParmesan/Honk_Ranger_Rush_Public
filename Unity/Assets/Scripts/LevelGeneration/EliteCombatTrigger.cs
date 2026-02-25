using UnityEngine;

public class EliteCombatTrigger : MonoBehaviour
{ 
    public BoxCollider Trigger;
    public EliteCombatRoomController parent;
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
        Trigger.size = size;
        Trigger.isTrigger = true;
    }

    void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            parent?.PlayerLeftTrigger(Trigger,other);
        }
    }
}
