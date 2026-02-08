using PrimordialInterfaces;
using StatList;
using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class ShrineTrigger : MonoBehaviour, IHealth
{
    [SerializeField] GameObject BrokenShrinePrefab;

    const int NUMB_OF_HITS_TO_BREAK = 3;
    const float SHAKE_DURATION = 0.5f;
    const float SHAKE_AMOUNT = 0.1f;

    int currentHitCount = 0;
    public int GetHealth()
    {
        return currentHitCount;
    }

    public void ReceiveAttack(DamageData newAttack)
    {
        //TODO Shake shrine on hit
        StartCoroutine(Shake());
        currentHitCount += (currentHitCount+1 < NUMB_OF_HITS_TO_BREAK) ? 1 : DestroyShrine();
    }

    public void SetHealth(int amount)
    {
        currentHitCount = amount;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {



    }
    // Update is called once per frame
    void Update()
    {
       
    }
    int DestroyShrine()
    {
        //swap to broken shirne
        Instantiate(BrokenShrinePrefab,gameObject.transform.position,BrokenShrinePrefab.transform.rotation);
        Destroy(gameObject);

        return NUMB_OF_HITS_TO_BREAK;
    }
    private IEnumerator Shake()
    {
        Vector3 OGPOS = transform.localPosition;
        float time = 0f;
        while (time < SHAKE_DURATION)
        {
            transform.localPosition = OGPOS + (Random.insideUnitSphere * SHAKE_AMOUNT);
            time += Time.deltaTime;
            yield return null; 
        }
        transform.localPosition = OGPOS;
    }
}