using UnityEngine;

namespace ItemInterfaces
{
    public interface IHealth
    {
        void Damage(int amount);
        void Heal(int amount);
        void SetHealth(int amount);
        int GetHealth();
    }

}
