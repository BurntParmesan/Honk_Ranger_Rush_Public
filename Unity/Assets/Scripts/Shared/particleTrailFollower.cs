using UnityEngine;

public class particleTrailFollower : MonoBehaviour
{
    public void Detatch()
    {
        this.GetComponent<ParticleSystem>().loop = false;
        this.transform.parent = null;
    }
}
