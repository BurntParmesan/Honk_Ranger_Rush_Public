using UnityEngine;

public class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager Instance { get; private set; }

    public ItemSpawner ItemSpawner { get; private set; }

    private void OnEnable()
    {
        //Set this instance of the GameManager as the primary
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        ItemSpawner = new ItemSpawner();
    }
}
