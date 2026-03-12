using NUnit.Framework;
using NUnit.Framework.Constraints;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// File Created: 16/01/2026
// Author: Aimee Shields
// A task list that contains the player's per-level tasks and updates them
// when progress towards their goals are made.
//
// Ver. 0.01: 16/01/2026: Aimee Shields
// +Set up tasks contained by task list
// +Set up task generation logic on load
//
// Ver. 0.02: 02/02/2026: Aimee Shields
// + Extracted kill quota type task generation into separate function
//
// Ver 0.03: 02/27/2025: Daniel Azevedo
// + Added tutorial support

//
// Ver. 0.04: 22/02/2026: Felix Turgeon
// + updated event signature
// 
// Ver. 0.05: 25/02/2026: Felix Turgeon
// + Added Elite room task, and moved onTaskComplete to be at the task level

public class TaskList : MonoBehaviour 
{
    // Contained Tasks
    // Hardcoded temp to ensure one task of each difficulty,
    // can be reworked to be dynamically generated later
 
    TaskItem taskOne;
    TaskItem taskTwo;
    TaskItem taskThree;

    //Getters
    public TaskItem TaskOne     { get { return taskOne;     } }
    public TaskItem TaskTwo     { get { return taskTwo;     } }
    public TaskItem TaskThree   { get { return taskThree;   } }



    public void AssignListeners()
    {
        GameManager gameManager = GameManager.Instance;
        gameManager.HonkEventManager.enemyKilledEvent.AddListener(OnEnemyKilled);
    }
    public void Init()
    {
        taskOne = new TaskItem();
        taskTwo = new TaskItem();
        taskThree = new TaskItem();
    }

    
    public void GenerateAllTasks()
    {
        if (GameManager.Instance.inTutorial)
            return;

        taskOne.ResetTask();
        taskTwo.ResetTask();
        taskThree.ResetTask();

        // By default, generate one task of each difficulty
        // can be adjusted later to make easier or harder tasks
        taskOne.AssignDifficulty(TaskDifficulty.Easy);
        taskTwo.AssignDifficulty(TaskDifficulty.Medium);
        taskThree.AssignDifficulty(TaskDifficulty.Hard);

        GenerateTask(taskOne);
        GenerateTask(taskTwo);
        GenerateTask(taskThree);
    }

    public void GenerateTask(TaskItem task)
    {
        //Auto assign task as kill quota for testing, TODO generate type randomly
        task.AssignType(TaskType.KillQuota);
        GenerateKillQuotaTask(task);
    }

    void GenerateKillQuotaTask(TaskItem task)
    {
        // note: needs to run AFTER rest of level loads for this to work.
        EnemyManager enemyManager = GameObject.FindFirstObjectByType<EnemyManager>();

        if (enemyManager != null)
        {
            if (enemyManager.Enemies.Count <= 0)
            {
                return;
            }
        }
        // Get Enemy List, pull random enemy type from list and assign as target
        int randomEnemy = Random.Range(0, enemyManager.Enemies.Count);
        string targetName = enemyManager.Enemies[randomEnemy].GetComponent<EnemyObject>().honkEntity.myDefinition.entityName;
        task.AssignTarget(targetName);

        // get number of that enemy type in the current list
        int numAvailableTargets = 0;
        for (int i = 0; i < enemyManager.Enemies.Count; i++)
        {
            EnemyObject enemy = enemyManager.Enemies[i].GetComponent<EnemyObject>();
            if (enemy.honkEntity.myDefinition.entityName == targetName)
            {
                numAvailableTargets++;
            }
        }

        // Assign num of targets based on total available in the level and difficulty
        // Fraction of enemies in quota hardcoded for testing
        int targetQuota = 0;

        if (task.Difficulty == TaskDifficulty.Easy)
        {
            targetQuota = numAvailableTargets / 4; // rounds to nearest even number
        }
        else if (task.Difficulty == TaskDifficulty.Medium)
        {
            targetQuota = numAvailableTargets / 3;
        }
        else
        {
            targetQuota = numAvailableTargets / 2;
        }

        task.AssignQuota(targetQuota);
        task.SetTitle();
        task.SetProgressString();
    }

    void GenerateTimeTrialTask(TaskItem task)
    {
        // TODO: time trial logic
    }
    public void GenerateEliteRoomTask(TaskItem task,List<GameObject> enemiesToKill)
    {
        task.AssignType(TaskType.KillQuota);
        task.anyTarget = true;
        task.AssignTarget("All enemies");
        int targetQuota = enemiesToKill.Count;

        task.AssignQuota(targetQuota);
        task.SetTitle();
        task.SetProgressString();
    }

 public void OnEnemyKilled(HonkEventType type, string name, HonkEntity ent, object value)
    {
        if ((TaskOne.Target == name || TaskOne.anyTarget) && TaskOne.isComplete == false)     { TaskOne.UpdateProgress(1); }
        if ((TaskTwo.Target == name || TaskTwo.anyTarget) && TaskTwo.isComplete == false)     { TaskTwo.UpdateProgress(1); }
        if ((TaskThree.Target == name || TaskThree.anyTarget) && TaskThree.isComplete == false)   { TaskThree.UpdateProgress(1); }
    }

    void TaskComplete()
    {

    }
}
