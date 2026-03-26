using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

// File Created: 16/01/2026
// Author: Aimee Shields
// A basic task item used to track a specific assigned goal
// given to the player at the start of each level.
//
// Ver. 0.01: 16/01/2026: Aimee Shields
// +Created TaskType and TaskDifficulty enumerators
// +Set up basic properties and functions (ie. setters/getters)
// +Tasks generate their own UI text based on given properties
// 
// Ver. 0.02: 25/02/2026: Felix Turgeon
// + Added event for when task is completed, an support for any target instead of one specific enemy type
//
// Ver 0.03: 23/03/2026: Felix Turgeon
// + several small access changes to work with new ui element
//
// Ver 0.04: 24/03/2026: Felix Turgeon
// + removed pluralization if there's only one enemy to defeat

//Refers to the type of task the player has to execute
public enum TaskType
{
    Unknown,
    KillQuota,      // eg. 'Cleanse 5 Rabbits', ect.
    TimeTrial       // eg. 'Beat Level in XYZ seconds'
}

public enum TaskDifficulty
{
    Unknown, 
    Easy,
    Medium,
    Hard,
    Blank
}

public class TaskItem {
    // Task Components
    public float goalTracker;                 // Tracks the task's ongoing progress towards completion
    public float goalQuota;                   // Refers to the target number the goal tracker needs to meet    
    private string taskObjectiveTarget;      // The relevant object to the task; ie. enemy type
    private TaskType taskType;
    private TaskDifficulty taskDifficulty;
    public string taskText;                 // Text that displays in the UI
    private float taskTimer;
    private TaskList taskList;
    public bool anyTarget;
    public UnityEvent onTaskComplete;
    private bool isComplete;
    private bool isLocked;      // indicates task is no longer able to be completed (ie. failed time trial)
    private bool rewardCollected;
    public bool taskHasReward = true;
    private EnemyDropTable dropTable;

    // string converts for ui usage
    public string taskProgressString;
    public string taskTitle;
    // Setters
    public void AssignTarget(string target)                 {   taskObjectiveTarget = target;   }
    public void AssignQuota(float quota)                    {   goalQuota = quota;              }
    public void AssignType(TaskType type)                   {   taskType = type;                }
    public void AssignDifficulty(TaskDifficulty difficulty) {   taskDifficulty = difficulty;    }

    public void SetProgressString() { taskProgressString = goalTracker.ToString() + "/" + goalQuota.ToString(); }
    public int TaskNum { get; set; }

    public void SetDropTable(EnemyDropTable table) { dropTable = table; }

    // Getters
    public string Target                { get   { return taskObjectiveTarget;   } }
    public float Quota                  { get   { return goalQuota;             } }
    public TaskType Type                { get   { return taskType;              } }
    public TaskDifficulty Difficulty    { get   { return taskDifficulty;        } }
    public string TaskProgress          { get   { return taskProgressString;    } }
    public bool TaskComplete            { get   { return isComplete;            } }
    public bool IsLocked                { get   { return isLocked;              } }
    public bool RewardCollected         { get   { return rewardCollected;       } }

    public TaskItem()
    {
        onTaskComplete = new UnityEvent();
        Init();
    }
    public void Init()
    {
        ResetTask();
        SetTitle();
        taskList = GameManager.Instance.PlayerInstance.taskList;
    }

    public void ResetTask()
    {
        goalTracker = 0;
        goalQuota = 0;
        taskTimer = 0.0f;
        taskObjectiveTarget = "TARGET_UNSET";
        taskType = TaskType.Unknown;
        taskDifficulty = TaskDifficulty.Unknown;
        taskTitle = "TITLE_UNSET";
        isComplete = false;
        isLocked = false;
        taskProgressString = ((int)goalTracker).ToString() + "/" + goalQuota.ToString();
        taskList = GameManager.Instance.PlayerInstance.taskList;
        dropTable = taskList.rewardTable;
        rewardCollected = false;
        taskText = GenerateTaskText();
    }

    public void SetTitle()
    {
        taskTitle = "";
        if (taskDifficulty == TaskDifficulty.Easy)
        {
            taskTitle += "Easy: ";
        }
        else if (taskDifficulty == TaskDifficulty.Medium)
        {
            taskTitle += "Medium: ";
        }
        else if (taskDifficulty == TaskDifficulty.Hard)
        {
            taskTitle += "Hard: ";
        }
        else
        {
            taskTitle = "";
        }

        if (taskType == TaskType.KillQuota)
        {
            taskTitle += "Cleanse Corruption";
        }
        else if (taskType == TaskType.TimeTrial)
        {
            taskTitle += "Time Trial";
        }
    }

    public void UpdateProgress(float update)
    {
        goalTracker += update;
        taskProgressString = goalTracker.ToString("F1") + "/" + goalQuota.ToString();
        if (goalTracker >= goalQuota)
        {
            if (taskType == TaskType.KillQuota)
            {
                TriggerComplete();
            }
            else if (taskType == TaskType.TimeTrial)
            {
                isLocked = true;
            }
        }
        GameManager.Instance.UI.RegenHudTaskList();
    }

    public void UpdateTimer(float deltaTime)
    { 
        taskTimer += deltaTime;

        if (taskTimer >= goalQuota && isComplete == false)
        {
            UpdateProgress(-1);
        }
    }

    private void TriggerComplete()
    {
        isComplete = true;
        if (TaskNum == 1)
        {
            GameManager.Instance.HonkEventManager.taskCompleteEvent.Invoke(HonkEventType.TaskEvent, "TaskOneComplete", null, GameManager.Instance.PlayerInstance);
            //taskList.onTaskComplete.Invoke(HonkEventType.TaskEvent, "TaskOneComplete", null, GameManager.Instance.PlayerInstance);
        }
        if (TaskNum == 2)
        {
            GameManager.Instance.HonkEventManager.taskCompleteEvent.Invoke(HonkEventType.TaskEvent, "TaskTwoComplete", null, GameManager.Instance.PlayerInstance);
            //taskList.onTaskComplete.Invoke(HonkEventType.TaskEvent, "TaskTwoComplete", null, GameManager.Instance.PlayerInstance);
        }
        if (TaskNum == 3)
        {
            GameManager.Instance.HonkEventManager.taskCompleteEvent.Invoke(HonkEventType.TaskEvent, "TaskThreeComplete", null, GameManager.Instance.PlayerInstance);
            //taskList.onTaskComplete.Invoke(HonkEventType.TaskEvent, "TaskThreeComplete", null, GameManager.Instance.PlayerInstance);
        }
        // TODO: trigger rewards
        onTaskComplete.Invoke();
    }

    public string GenerateTaskText()
    {
        string TaskText = "";

        switch (taskType)
        {
            case TaskType.Unknown:
                break;
            case TaskType.KillQuota:
                TaskText += "Defeat " + goalQuota + " " + taskObjectiveTarget;
                if(goalQuota > 1)
                {
                    TaskText += "s";
                }
                TaskText += ".";

                break;
            case TaskType.TimeTrial:
                TaskText += "Exit the level in " + goalQuota + " seconds.";
                break;
        }

        return TaskText;
    }

    public void GenerateTaskReward()
    {
        if (taskHasReward)
        {
            //ConsumableDefinition gooseScroll = ProgressionManager.Instance.ItemSpawner.GetItemByName("GooseScroll") as ConsumableDefinition;
            if (Difficulty == TaskDifficulty.Easy)
            {
                GameManager.Instance.UI.ShowRewardScreen(taskList.LootGenerator.SetupLootReward(Difficulty, dropTable), ItemsGeneric.EItemRarity.Common);
            }
            else if (Difficulty == TaskDifficulty.Medium)
            {
                GameManager.Instance.UI.ShowRewardScreen(taskList.LootGenerator.SetupLootReward(Difficulty, dropTable), ItemsGeneric.EItemRarity.Uncommon);
            }
            else
            {
                GameManager.Instance.UI.ShowRewardScreen(taskList.LootGenerator.SetupLootReward(Difficulty, dropTable), ItemsGeneric.EItemRarity.Rare);
            }
        }
        rewardCollected = true;
    }
}
