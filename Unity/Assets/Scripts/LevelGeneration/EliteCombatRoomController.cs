// File created: 24/02/2026
// Author: Felix Turgeon
// Controls a single room within an elite node level, handles locking the player in, spawning enemies, and creating a task
// 
// Ver. 0.1: 25/02/2026: Felix Turgeon
// + Added task support, but front end don't work :(
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class EliteCombatRoomController : MonoBehaviour
{
    //this whole thing needs a bit of a rework already, the triggers should be replaced with the one way ones used in the rest rooms - done
    // there are two bugs, one where the exits and paths don't align, and another where something is out of range and it crashes and burns and dies and crashes and burns and burns and burns and oh god everything is bad forever - FIXED :D
    //  and the player spawns below the floor, why -done
    //   next is to figure out the task thing to get it to give you a task when you enter the room, and then clear the room when you complete it - Done
    //    then, reduce the amount of enemies that spawn, add gooses
    //     and add some visual to show that the exits are blocked off
    //      and and give a lil reward when you beat the level - done
    public EliteCombatTrigger entranceTrigger;
    public EliteCombatTrigger exitTrigger;
    public List<LevelTile> RoomTiles;
    List<GameObject> enemies;
    bool inProgress = false;
    bool complete = false;
    public TileScriptableObject tileData;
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
        entranceTrigger.SetTrigger(this,pos,size,false);
    }

    public void SetExitTrigger(Vector3 pos,Vector3 size)
    {
        exitTrigger.SetTrigger(this, pos, size, true);
        //exitTrigger.transform.position = pos;
        //exitTrigger.transform.position += new Vector3(0, size.y / 2, 0);
        //exitTrigger.size = new Vector3(size.x, size.y, 1);
        //exitTrigger.isTrigger = true;
    }
    public void SetRoomTiles(List<LevelTile> tiles,TileScriptableObject tileData)
    {
        RoomTiles = tiles;
        this.tileData = tileData;
    }
    public void PlayerLeftTrigger(BoxCollider collider, Collider other)
    {
        if (complete || inProgress) return;
        inProgress =true;
        var direction = collider.transform.position - other.transform.position;
        direction.Normalize();

        if(direction.z < 0)
        {
            //entranceTrigger.Trigger.isTrigger = false;
            exitTrigger.Trigger.isTrigger = false;
            entranceTrigger.EnableWall();
            exitTrigger.EnableWall();
            if(collider == entranceTrigger.Trigger)
            {
                //player entered the room, spawn enemies and create a task to defeat them
                spawnEnemies();
                if(GameManager.Instance.PlayerInstance.taskList.TaskOne == null)
                {
                    GameManager.Instance.PlayerInstance.taskList.Init();
                }
                GameManager.Instance.PlayerInstance.taskList.TaskOne.ResetTask();
                GameManager.Instance.PlayerInstance.taskList.GenerateEliteRoomTask(GameManager.Instance.PlayerInstance.taskList.TaskOne,enemies);
                GameManager.Instance.PlayerInstance.taskList.TaskOne.taskTitle = "PLEASEPLEASEPLEASEPLEASEPLEASEPLEASEPLEASEPLEASE";
                Debug.Log("NEW TASK GIVEN GO CHECK");
                GameManager.Instance.PlayerInstance.taskList.TaskOne.onTaskComplete.AddListener(RoomTaskCompleted);

                //this isn't working :()
            }
            else if(collider == exitTrigger)
            {
                //despawn the enemies? remove the task?
                //who knows
            }
        }
    }

    void spawnEnemies()
    {
        //make enemies spawn in the room
        var roomSize = Vector3.Distance(RoomTiles.First().transform.position, RoomTiles.Last().transform.position);
        enemies = EnemyManager.Instance.SpawnEliteLevel(RoomTiles, roomSize);
        enemies.ForEach(x=>
        {
            x.GetComponentInChildren<EnemyBroadcaster>().MakeAngry();
            x.GetComponent<EnemyObject>().honkEntity.AggressionMeter = 1000;
        });
    }
    public void RoomTaskCompleted()
    {
        GameManager.Instance.PlayerInstance.taskList.TaskOne.onTaskComplete.RemoveListener(RoomTaskCompleted);
        Debug.Log("levelDone!");
        entranceTrigger.gameObject.SetActive(false);
        exitTrigger.gameObject.SetActive(false);
        complete = true;
    }
}
