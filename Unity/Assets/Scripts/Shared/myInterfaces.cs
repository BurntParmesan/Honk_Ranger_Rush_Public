// Ver. 0.0.2: 11/10/2025: Felix Turgeon
// +Updated Damage function to use DamageData struct

// Ver. 0.0.3: 14/10/2025: Michael Vogl
// +Added UpdateDamage and ReceiveAttack functions
using StatList;

namespace PrimordialInterfaces
{
    //Interface for health management. Relies on IStats
    public interface IHealth
    {
        void SetHealth(int amount);
        int GetHealth();
        void ReceiveAttack(DamageData newAttack);
    }

    //Interface for storing the entity's stats
    public interface IStats
    {
        public EntityStats EntityStats();
    }


}
