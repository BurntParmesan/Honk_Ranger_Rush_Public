using System.Collections.Generic;
using RewardTools;
using UnityEngine;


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

// Ver. 0.06: 09/03/2026: Aimee Shields
// + TaskItems now know their number within the list on init for UI purposes
// - lowered number of targets selected for killQuota
// + Added reference to loot generator for easy access to loot functions
//
// Ver 0.07: 23/03/2026: Felix Turgeon
// + Calls to update HUD on task updates
//
// Ver 0.08: 04/04/2026: Thomas Rozon
// + Kill quota tasks now have a minimum of 1
// + Now generates tasks based on how many enemy types are in a normal combat node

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

    [SerializeField] public EnemyDropTable rewardTable;

    bool bossKillTaskGen = false;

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

        bossKillTaskGen = false;

        taskOne.ResetTask();
        taskTwo.ResetTask();
        taskThree.ResetTask();

        // By default, generate one task of each difficulty
        // can be adjusted later to make easier or harder tasks
        taskOne.AssignDifficulty(TaskDifficulty.Easy);
        taskTwo.AssignDifficulty(TaskDifficulty.Medium);
        taskThree.AssignDifficulty(TaskDifficulty.Hard);        
        
        GenerateTask(taskOne);

        if (EnemyManager.Instance.numEnemyTypes > 1 || OverworldMapManager.Instance.currentNodeType != ENodeType.NormalCombat)
        {
            GenerateTask(taskTwo);
        }

        else
        {
            GenerateBlankTask(taskTwo);
        }

        if (EnemyManager.Instance.numEnemyTypes > 2 || OverworldMapManager.Instance.currentNodeType != ENodeType.NormalCombat)
        {
            GenerateTask(taskThree);
        }

        else
        {
            GenerateBlankTask(taskThree);
        }

        taskOne.TaskNum = 1;
        taskTwo.TaskNum = 2;
        taskThree.TaskNum = 3;
        GameManager.Instance.UI.RegenHudTaskList();
    }

    public void GenerateTask(TaskItem task)
    {
        ENodeType nodeType = OverworldMapManager.Instance.currentNodeType;

        if (nodeType == ENodeType.Boss)
        {
            if (bossKillTaskGen == false)
            {
                task.AssignType(TaskType.KillQuota);
                GenerateKillQuotaTask(task);
                bossKillTaskGen = true;
            }
            else
            {
                //task.AssignType(TaskType.TimeTrial);
                //GenerateTimeTrialTask(task);
                GenerateBlankTask(task);
            }
        }
        else if (nodeType == ENodeType.NormalCombat)
        {
            //int taskTypeNum = Random.Range(0, 4);
            task.AssignType(TaskType.KillQuota);
            GenerateKillQuotaTask(task);
            //int taskTypeNum = 1;

            //if (taskTypeNum % 2 == 0)
            //{
            //    task.AssignType(TaskType.TimeTrial);
            //    GenerateTimeTrialTask(task);
            //}
            //else
            //{
            //    task.AssignType(TaskType.KillQuota);
            //    GenerateKillQuotaTask(task);
            //}
        }
        else if (nodeType == ENodeType.Rest)
        {
            GenerateBlankTask(task);
        }

        task.taskText = task.GenerateTaskText();
        GameManager.Instance.UI.RegenHudTaskList();
    }

    void GenerateBlankTask(TaskItem task)
    {
        task.AssignQuota(0);
        task.AssignTarget("");
        task.SetTitle();
        task.SetProgressString();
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
        ENodeType nodeType = OverworldMapManager.Instance.currentNodeType;

        if (nodeType == ENodeType.Boss)
        {
            targetQuota = 1;
        }
        else
        {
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
        }

        if (targetQuota == 0)
            targetQuota++;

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
        task.taskText = "Cleanse all enemies!";
        task.SetProgressString();
        task.taskHasReward = false;
        task.SetTitle();
        GameManager.Instance.UI.RegenHudTaskList();
    }

    public void OnEnemyKilled(HonkEventType type, string name, HonkEntity ent, object value)
    {
        if ((TaskOne.Target == name || TaskOne.anyTarget) && TaskOne.TaskComplete == false)     { TaskOne.UpdateProgress(1); }
        if ((TaskTwo.Target == name || TaskTwo.anyTarget) && TaskTwo.TaskComplete == false)     { TaskTwo.UpdateProgress(1); }
        if ((TaskThree.Target == name || TaskThree.anyTarget) && TaskThree.TaskComplete == false)   { TaskThree.UpdateProgress(1); }
    }

}
