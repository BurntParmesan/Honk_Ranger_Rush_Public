using NUnit.Framework;
using Mono.Cecil.Cil;
using NUnit.Framework.Constraints;
using System.Collections.Generic;
using RewardTools;
using UnityEngine;
using UnityEngine.Events;


// File Created: 16/01/2026
// Author: Aimee Shields
// A task list that contains the player's per-level tasks and updates them
// when progress towards their goals are made.
//
// Ver. 0.01: 16/01/2026: Aimee Shields
// + Set up tasks contained by task list
// + Set up task generation logic on load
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

    //Event
    public HonkEvent onTaskComplete;

    //Getters
    public TaskItem TaskOne     { get { return taskOne;     } }
    public TaskItem TaskTwo     { get { return taskTwo;     } }
    public TaskItem TaskThree   { get { return taskThree;   } }

    LootGeneration lootGenerator;
    public LootGeneration LootGenerator {  get { return lootGenerator; } }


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
        onTaskComplete = new HonkEvent();
        lootGenerator = new LootGeneration();
    }

    // Update is called once per frame
    public void Update()
    {
        if (taskOne.Type == TaskType.TimeTrial && taskOne.IsLocked == false)
        {
            taskOne.UpdateProgress(Time.deltaTime);
        }

        if (taskTwo.Type == TaskType.TimeTrial && taskTwo.IsLocked == false)
        {
            taskTwo.UpdateProgress(Time.deltaTime);
        }

        if (taskThree.Type == TaskType.TimeTrial && taskThree.IsLocked == false)
        {
            taskThree.UpdateProgress(Time.deltaTime);
        }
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
        taskOne.TaskNum = 1;
        taskTwo.TaskNum = 2;
        taskThree.TaskNum = 3;
    }

    public void GenerateTask(TaskItem task)
    {
        //int taskTypeNum = Random.Range(0, 4);
        int taskTypeNum = 1;

        if (taskTypeNum % 2 == 0)
        {
            task.AssignType(TaskType.TimeTrial);
            GenerateTimeTrialTask(task);
        }
        else
        {
            task.AssignType(TaskType.KillQuota);
            GenerateKillQuotaTask(task);
        }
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

        bool isDuplicate = true;
        int randomEnemy = 0;
        string targetName = "";

        while (isDuplicate)
        {
            randomEnemy = Random.Range(0, enemyManager.Enemies.Count);
            targetName = enemyManager.Enemies[randomEnemy].GetComponent<EnemyObject>().honkEntity.myDefinition.entityName;

            if (TaskOne.Target != targetName && TaskTwo.Target != targetName && TaskThree.Target != targetName) 
            { 
                isDuplicate = false;
            }
        }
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
            targetQuota = numAvailableTargets / 6; // rounds to nearest even number
        }
        else if (task.Difficulty == TaskDifficulty.Medium)
        {
            targetQuota = numAvailableTargets / 5;
        }
        else
        {
            targetQuota = numAvailableTargets / 4;
        }

        task.AssignQuota(targetQuota);
        task.SetTitle();
        task.SetProgressString();
    }

    // Generates a classic time trial style task where the goal is to reach the end of the level 
    // in a certain amount of time. Can be adjusted to separately ask for a separate goal 
    // ie. number of enemies cleansed or shrine beaten in time limit.
    void GenerateTimeTrialTask(TaskItem task)
    {
        // TODO: time trial logic

        // Time trials don't have a kill target by default
        task.AssignTarget("TIME_TRIAL");

        float targetQuota = 0;
        if (task.Difficulty == TaskDifficulty.Easy)
        {
            targetQuota = 120.0f;
        }
        else if (task.Difficulty == TaskDifficulty.Medium)
        {
            targetQuota = 90.0f;
        }
        else
        {
            targetQuota = 60.0f;
        }
        task.AssignQuota(targetQuota);
        task.SetTitle();
        task.SetProgressString();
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
        if ((TaskOne.Target == name || TaskOne.anyTarget) && TaskOne.TaskComplete == false)     { TaskOne.UpdateProgress(1); }
        if ((TaskTwo.Target == name || TaskTwo.anyTarget) && TaskTwo.TaskComplete == false)     { TaskTwo.UpdateProgress(1); }
        if ((TaskThree.Target == name || TaskThree.anyTarget) && TaskThree.TaskComplete == false)   { TaskThree.UpdateProgress(1); }
    }

    void TaskComplete(HonkEventType type, string name, HonkObject obj, HonkEntity entity)
    {
        // trigger rewards here
        ConsumableDefinition gooseScroll = ProgressionManager.Instance.ItemSpawner.GetItemByName("GooseScroll") as ConsumableDefinition;
        if (name == "TaskOneComplete")
        {
            GameManager.Instance.UI.ShowCheckedPullTab(1);
            GameManager.Instance.UI.HidePullTab(1);

            //GameManager.Instance.UI.ShowRewardScreen(gooseScroll.SetupLootReward(), ItemsGeneric.EItemRarity.Common);
        }
        else if (name == "TaskTwoComplete")
        {
            GameManager.Instance.UI.ShowCheckedPullTab(2);
            GameManager.Instance.UI.HidePullTab(2);
            //GameManager.Instance.UI.ShowRewardScreen(gooseScroll.SetupLootReward(), ItemsGeneric.EItemRarity.Uncommon);
        }
        else if (name == "TaskThreeComplete")
        {
            GameManager.Instance.UI.ShowCheckedPullTab(3);
            GameManager.Instance.UI.HidePullTab(3);
            //GameManager.Instance.UI.ShowRewardScreen(gooseScroll.SetupLootReward(), ItemsGeneric.EItemRarity.Rare);
        }
    }



}
