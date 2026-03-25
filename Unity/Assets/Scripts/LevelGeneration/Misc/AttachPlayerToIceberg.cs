using UnityEngine;

public class AttachPlayerToIceberg : MonoBehaviour
{
    public bool DriftActive = false;
    [SerializeField]GameObject MainIceberg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (DriftActive)
        {
            if (collision.collider.CompareTag("Player"))
            {
                collision.collider.transform.SetParent(transform);
            }
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (DriftActive)
        {
            if (collision.collider.CompareTag("Player"))
            {
                collision.collider.transform.SetParent(MainIceberg.transform);
            }
        }
    }
}
