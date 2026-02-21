// Ver. 0.0.2: 11/10/2025: Felix Turgeon
// +Updated Damage function to use DamageData struct

// Ver. 0.0.3: 14/10/2025: Michael Vogl
// +Added UpdateDamage and ReceiveAttack functions

// Ver 0.0.4: 19/01/2026: Felix Turegeon
// +Created ISavable interface
using StatList;
using UnityEngine;
using UnityEngine.VFX;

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
    public interface IInteractable
    {
        struct STitleAndBodyTextForUI
        {
            //TODO maybe add interact key here if we need something other then default
            public string title;
            public string body;
        }
        public void SetTitleAndBodyText(STitleAndBodyTextForUI titleAndBody=new STitleAndBodyTextForUI()); //used for Interaction UI
        public STitleAndBodyTextForUI GetTitleAndBodyText();//used for Interaction UI
        public void Interact(GameObject interactor=null);//used to trigger object
        public bool DisplayInteractBind();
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
