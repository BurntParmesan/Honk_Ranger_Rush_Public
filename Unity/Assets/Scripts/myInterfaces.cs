// Ver. 0.0.2: 11/10/2025: Felix Turgeon
// +Updated Damage function to use DamageData struct

// Ver. 0.0.3: 14/10/2025: Michael Vogl
// +Added UpdateDamage and ReceiveAttack functions
using NUnit.Framework;
using UnityEngine;
namespace ItemInterfaces
{
    public interface IHealth
    {
        void Damage(DamageData data);
        void Heal(int amount);
        void SetHealth(int amount);
        int GetHealth();

        void UpdateDamage();
        void ReceiveAttack(DamageData newAttack);
    }
}
