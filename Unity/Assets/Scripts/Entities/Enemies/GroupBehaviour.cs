using UnityEngine;
// File Created: 12/03/2026
// Author: Samuel Hogan
// Indicates that this is a rabbit
//
// Ver. 0.1.2: 15/03/2026: Samuel Hogan
// + Changed from IAmARabbit to GroupBehaviour
// + Added SetHomeGroup function to store the group that this belongs to

public class GroupBehaviour : MonoBehaviour
{
    public RabbitGroup homeGroup;
    public int myIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetHomeGroup(RabbitGroup homeGroup, int index)
    {
        this.homeGroup = homeGroup;
        myIndex = index;
    }

    public void SetMyIndex(int index)
    {
        myIndex = index;
    }

}
