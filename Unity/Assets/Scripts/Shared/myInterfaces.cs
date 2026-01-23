// Ver. 0.0.2: 11/10/2025: Felix Turgeon
// +Updated Damage function to use DamageData struct

// Ver. 0.0.3: 14/10/2025: Michael Vogl
// +Added UpdateDamage and ReceiveAttack functions

// Ver 0.0.4: 19/01/2026: Felix Turegeon
// +Created ISavable interface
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

namespace SavingInterfaces
{
    //used to communicate with the save manager
    public interface ISavable
    {
        public void SaveAllData();
        public void LoadAllData();
        
    }
}
