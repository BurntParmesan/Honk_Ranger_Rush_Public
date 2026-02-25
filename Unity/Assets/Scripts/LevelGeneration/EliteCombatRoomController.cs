using System.Threading.Tasks;
using UnityEngine;

public class EliteCombatRoomController : MonoBehaviour
{
    //okay so, two triggers, one for entering, one for exiting
    //both are triggers at first, but when the player passes through, they turn into full walls

    //need to copy whatever is being done for the goose shrine to spawn enemies in the room once the player is in it

    //okay, so they're being placed now, but they need events that check for the player exiting them, and what direction they're being exited from

    public EliteCombatTrigger entranceTrigger;
    public EliteCombatTrigger exitTrigger;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetEntranceTrigger(Vector3 pos,Vector3 size)
    {
        entranceTrigger.SetTrigger(this,pos,size);
    }

    public void SetExitTrigger(Vector3 pos,Vector3 size)
    {
        exitTrigger.SetTrigger(this,pos,size);
    }
    public void PlayerLeftTrigger(BoxCollider collider, Collider other)
    {
        var direction = collider.transform.position - other.transform.position;
        direction.Normalize();

        if(direction.z < 0)
        {
            entranceTrigger.Trigger.isTrigger = false;
            exitTrigger.Trigger.isTrigger = false;

            if(collider == entranceTrigger.Trigger)
            {
                //player entered the room, spawn enemies and create a task to defeat them
                
                GameManager.Instance.PlayerInstance.taskList.TaskOne.ResetTask();
                GameManager.Instance.PlayerInstance.taskList.TaskOne.AssignDifficulty(TaskDifficulty.Easy);
                GameManager.Instance.PlayerInstance.taskList.GenerateTask(GameManager.Instance.PlayerInstance.taskList.TaskOne);
                GameManager.Instance.PlayerInstance.taskList.TaskOne.taskTitle = "FUCKKKK";

                //this isn't working :()
            }else if(collider == exitTrigger.Trigger)
            {
                //despawn the enemies?
            }
        }
    }
}
