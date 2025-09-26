using UnityEngine;
using ItemInterfaces;

public class EnemyInstance : MonoBehaviour, IHealth
{
    private int enemyHealth;
    private int enemyMaxHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Damage the enemy by the set amount, clamped between 0 and Max Health
    public void Damage(int amount)
    {
        enemyHealth = Mathf.Clamp(enemyHealth - amount, 0, enemyHealth);
    }

    //Heal the enemy by the set amount, clamped between 0 and Max Health
    public void Heal(int amount)
    {
        enemyHealth = Mathf.Clamp(enemyHealth + amount, 0, enemyHealth);
    }

    //Directly set the enemy's health, clamped between 0 and 10Max Health
    public void SetHealth(int amount)
    {
        enemyHealth = Mathf.Clamp(amount, 0, enemyHealth);
    }

    //Get the enemy's health
    public int GetHealth()
    {
        return enemyHealth;
    }
}
