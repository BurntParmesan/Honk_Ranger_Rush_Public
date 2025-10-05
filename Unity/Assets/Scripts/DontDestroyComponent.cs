using UnityEngine;

public class DontDestroyComponent : MonoBehaviour
{
    [HideInInspector]
    public string objectID;
    private void Awake()
    {
        objectID = name + transform.position.ToString() + transform.eulerAngles.ToString();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var obj in Object.FindObjectsByType<DontDestroyComponent>(FindObjectsSortMode.InstanceID))
        {
            if (obj != this)
            {
                if (obj.objectID == objectID)
                {
                    Destroy(gameObject);
                }
            }
        }

        DontDestroyOnLoad(gameObject);
        
    }

}
