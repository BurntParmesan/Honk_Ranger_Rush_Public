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
    Hard
}

public class TaskItem {
    // Task Components
    private int goalTracker;                 // Tracks the task's ongoing progress towards completion
    private int goalQuota;                   // Refers to the target number the goal tracker needs to meet    
    private string taskObjectiveTarget;      // The relevant object to the task; ie. enemy type
    private TaskType taskType;
    private TaskDifficulty taskDifficulty;
    private string taskText;                 // Text that displays in the UI
    public bool isComplete;
    public bool anyTarget;
    public UnityEvent onTaskComplete;
    // string converts for ui usage
    public string taskProgressString;
    public string taskTitle;
    // Setters
    public void AssignTarget(string target)                 {   taskObjectiveTarget = target;   }
    public void AssignQuota(int quota)                      {   goalQuota = quota;              }
    public void AssignType(TaskType type)                   {   taskType = type;                }
    public void AssignDifficulty(TaskDifficulty difficulty) {   taskDifficulty = difficulty;    }

    public void SetProgressString() { taskProgressString = goalTracker.ToString() + "/" + goalQuota.ToString(); }

    // Getters
    public string Target                { get   { return taskObjectiveTarget;   } }
    public int Quota                    { get   { return goalQuota;             } }
    public TaskType Type                { get   { return taskType;              } }
    public TaskDifficulty Difficulty    { get   { return taskDifficulty;        } }
    public string TaskProgress          { get   { return taskProgressString;    } }

    public TaskItem()
    {
        onTaskComplete = new UnityEvent();
    }
    public void Init()
    {
        ResetTask();
        taskText = GenerateTaskText();
        SetTitle();
    }

    public void ResetTask()
    {
        goalTracker = 0;
        goalQuota = 0;
        taskObjectiveTarget = "TARGET_UNSET";
        taskType = TaskType.Unknown;
        taskDifficulty = TaskDifficulty.Unknown;
        taskTitle = "TITLE_UNSET";
        isComplete = false;
        taskProgressString = goalTracker.ToString() + "/" + goalQuota.ToString();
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
        else
        {
            taskTitle += "Hard: ";
        }

        if (taskType == TaskType.KillQuota)
        {
            taskTitle += "Cleanse Corrupted Animals";
        }
        else if (taskType == TaskType.TimeTrial)
        {
            taskTitle += "Time Trial";
        }

    }

    public void UpdateProgress(int update)
    {
        goalTracker += update;
        taskProgressString = goalTracker.ToString() + "/" + goalQuota.ToString();
        if (goalTracker >= goalQuota)
        {
            TriggerComplete();
        }
    }


    private void TriggerComplete()
    {
        isComplete = true;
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
                TaskText += "Defeat " + goalQuota + " " + taskObjectiveTarget + "s.";
                break;
            case TaskType.TimeTrial:
                TaskText += "Exit the level in " + goalQuota + " seconds.";
                break;
        }

        return TaskText;
    }
}
