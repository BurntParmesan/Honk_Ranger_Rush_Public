// File created: 24/02/2026
// Author: Felix Turgeon
// Controls a single room within an elite node level, handles locking the player in, spawning enemies, and creating a task
// 
// Ver. 0.1: 25/02/2026: Felix Turgeon
// + Added task support, but front end don't work :(
// 
// Ver. 0.2: 26/02/2026: Felix Turgeon
// + added wall models and poof effect when things spawn
//
// Ver 0.3: 11/03/2026: Felix Turgeon
// + added support for final boss level
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Splines;

public class EliteCombatRoomController : MonoBehaviour
{
    public EliteCombatTrigger entranceTrigger;
    public EliteCombatTrigger exitTrigger;
    public List<LevelTile> RoomTiles;
    List<GameObject> enemies;
    bool inProgress = false;
    bool complete = false;
    bool isFinalBossRoom=false;
    public TileScriptableObject tileData;
    public GameObject VfxPoofPrefab;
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
    public void MarkAsFinalBossRoom()
    {
        exitTrigger.gameObject.SetActive(false);
        isFinalBossRoom = true;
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
            if (exitTrigger.gameObject.activeInHierarchy)
            {
                exitTrigger.EnableWall();
            }
            if(collider == entranceTrigger.Trigger)
            {
                //player entered the room, spawn enemies and create a task to defeat them
                StartCoroutine(spawnEnemies());
                if(GameManager.Instance.PlayerInstance.taskList.TaskOne == null)
                {
                    GameManager.Instance.PlayerInstance.taskList.Init();
                }
                GameManager.Instance.PlayerInstance.taskList.TaskOne.ResetTask();
                GameManager.Instance.PlayerInstance.taskList.GenerateEliteRoomTask(GameManager.Instance.PlayerInstance.taskList.TaskOne,enemies);
                GameManager.Instance.PlayerInstance.taskList.TaskOne.taskTitle = "Defeat all enemies! Go on, git em!";
                GameManager.Instance.PlayerInstance.taskList.TaskOne.onTaskComplete.AddListener(RoomTaskCompleted);
            }
            else if(collider == exitTrigger)
            {
                //despawn the enemies? remove the task?
                //who knows
                this.enabled = false;
            }
        }
    }

    IEnumerator spawnEnemies()
    {
        //make enemies spawn in the room
        var roomSize = Vector3.Distance(RoomTiles.First().transform.position, RoomTiles.Last().transform.position);
        if (isFinalBossRoom)
        {
            enemies = EnemyManager.Instance.SpawnFinalBoss(RoomTiles);

        }
        else
        {
            enemies = EnemyManager.Instance.SpawnEliteLevel(RoomTiles, roomSize);

        }
        //wait for them to exist
        yield return null;
        enemies.ForEach(x=>
        {
            x.GetComponentInChildren<EnemyBroadcaster>().MakeAngry();
            x.GetComponent<EnemyObject>().honkEntity.AggressionMeter = 1000;
        });

        enemies.ForEach(x => GameObject.Instantiate(VfxPoofPrefab, x.transform.position, Quaternion.identity));
    }
    public void RoomTaskCompleted()
    {
        GameManager.Instance.PlayerInstance.taskList.TaskOne.onTaskComplete.RemoveListener(RoomTaskCompleted);
        Debug.Log("levelDone!");

        foreach (Transform child in entranceTrigger.GetComponent<SplineInstantiate>().transform.GetChild(0))
        {
            GameObject.Instantiate(VfxPoofPrefab, child.transform.position, Quaternion.identity);
        }
        if (exitTrigger.gameObject.activeInHierarchy)
        {
            foreach (Transform child in exitTrigger.GetComponent<SplineInstantiate>().transform.GetChild(0))
            {
                GameObject.Instantiate(VfxPoofPrefab, child.transform.position, Quaternion.identity);
            }
        }
        entranceTrigger.gameObject.SetActive(false);
        exitTrigger.gameObject.SetActive(false);
        complete = true;
    }

}
