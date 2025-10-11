// Ver. 0.0.2: 11/10/2025: Felix Turgeon
// +Updated Damage function to use DamageData struct
using UnityEngine;

namespace ItemInterfaces
{
    public interface IHealth
    {
        void Damage(DamageData data);
        void Heal(int amount);
        void SetHealth(int amount);
        int GetHealth();
    }

}
