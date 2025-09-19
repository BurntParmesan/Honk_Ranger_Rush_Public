using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace MapButtonInterface
{
    public interface IPulse
    {
        void StartPulseEffect();
        void StopPulseEffect();
        IEnumerator PulseEffect();
    }

    public interface INodeHandler
    {
        void ConnectedNode(GameObject node);
        List<GameObject> GetConnectedNodes();
        bool IsAccessible();

        bool IsPlayerHere();
        void SetPlayerHere(bool playerHere);
        bool IsGoosed();

        void SetGoosed(bool goosed);
    }
}
