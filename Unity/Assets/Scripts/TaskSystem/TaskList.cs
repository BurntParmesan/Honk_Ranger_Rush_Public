using UnityEngine;

// File Created: 16/01/2026
// Author: Aimee Shields
// A task list that contains the player's per-level tasks and updates them
// when progress towards their goals are made.
//
// Ver. 0.01: 16/01/2026: Aimee Shields
// +
//
public class TaskList : MonoBehaviour
{
    // Contained Tasks
    TaskItem TaskOne;
    TaskItem TaskTwo;
    TaskItem TaskThree;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
    public void GenerateAllTasks()
    {
        TaskOne.ResetTask();
        TaskTwo.ResetTask();
        TaskThree.ResetTask();

        // By default, generate one task of each difficulty

    }

    public void GenerateTask(TaskItem task)
    {
        EnemyManager enemyManager = GameObject.FindFirstObjectByType<EnemyManager>();

        GameManager gameManager = GameObject.FindFirstObjectByType<GameManager>();
        // Get Level Type

        // Get Enemy List, pull random enemy type from list and assign as target
        int randomEnemy = Random.Range(0, enemyManager.Enemies.Count);
        string targetName = enemyManager.Enemies[randomEnemy].name;
        task.AssignTarget(targetName);

        // get number of that enemy type in the current list
        int numAvailableTargets = 0;

        for (int i = 0; i < enemyManager.Enemies.Count; i++) 
        {
            if (enemyManager.Enemies[i].name == targetName)
            {

            }
        }



    }

}
