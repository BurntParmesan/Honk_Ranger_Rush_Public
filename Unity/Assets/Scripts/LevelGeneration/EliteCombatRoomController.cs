using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class EliteCombatRoomController : MonoBehaviour
{
    //this whole thing needs a bit of a rework already, the triggers should be replaced with the one way ones used in the rest rooms
    // there are two bugs, one where the exits and paths don't align, and another where something is out of range and it crashes and burns and dies and crashes and burns and burns and burns and oh god everything is bad forever
    //  and the player spawns below the floor, why
    //   next is to figure out the task thing to get it to give you a task when you enter the room, and then clear the room when you complete it
    //    then, reduce the amount of enemies that spawn, add gooses
    //     and add some visual to show that the exits are blocked off
    //      and and give a lil reward when you beat the level
    public EliteCombatTrigger entranceTrigger;
    public EliteCombatTrigger exitTrigger;
    public List<LevelTile> RoomTiles;
    List<GameObject> enemies;
    bool complete = false;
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
    public void SetRoomTiles(List<LevelTile> tiles)
    {
        RoomTiles = tiles;
    }
    public void PlayerLeftTrigger(BoxCollider collider, Collider other)
    {
        if (!collider.isTrigger || complete) return;
        var direction = collider.transform.position - other.transform.position;
        direction.Normalize();

        if(direction.z < 0)
        {
            entranceTrigger.Trigger.isTrigger = false;
            exitTrigger.Trigger.isTrigger = false;

            if(collider == entranceTrigger.Trigger)
            {
                //player entered the room, spawn enemies and create a task to defeat them
                spawnEnemies();
                if(GameManager.Instance.PlayerInstance.taskList.TaskOne == null)
                {
                    GameManager.Instance.PlayerInstance.taskList.Init();
                }
                GameManager.Instance.PlayerInstance.taskList.TaskOne.ResetTask();
                GameManager.Instance.PlayerInstance.taskList.TaskOne.AssignDifficulty(TaskDifficulty.Easy);
                GameManager.Instance.PlayerInstance.taskList.GenerateTask(GameManager.Instance.PlayerInstance.taskList.TaskOne);
                GameManager.Instance.PlayerInstance.taskList.TaskOne.taskTitle = "PLEASEPLEASEPLEASEPLEASEPLEASEPLEASEPLEASEPLEASE";
                Debug.Log("NEW TASK GIVEN GO CHECK");

                //this isn't working :()
            }else if(collider == exitTrigger.Trigger)
            {
                //despawn the enemies? remove the task?
                //who knows
            }
        }
    }

    void spawnEnemies()
    {
        //make enemies spawn in the room
        enemies = EnemyManager.Instance.SpawnEliteLevel(RoomTiles);
        //can I somehow make them all b-line for the player?
        //Once you can get the task stuff working, replace this coroutine with a thing thats triggererd when the task is completed
        StartCoroutine(temp_checkIfEnemiesBeDead());
    }
    IEnumerator temp_checkIfEnemiesBeDead()
    {
        while(enemies.Where(x=> x != null).Any())
        {
            yield return new WaitForSeconds(0.5f);
        }
        Debug.Log("levelDone!");
        entranceTrigger.gameObject.SetActive(false);
        exitTrigger.gameObject.SetActive(false); ;
        complete = true;
        yield return null;
    }
}
