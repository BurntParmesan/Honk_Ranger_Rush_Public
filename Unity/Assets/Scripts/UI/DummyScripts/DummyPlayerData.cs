using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
// File Created: 13/09/2025
// Author: Félix Turgeon
// A temporary class to create and test data binding to the ui for weapons and abilities. Serves no real function.





public class DummyPlayerData : MonoBehaviour
{
    public List<DummyAbility> Abilities;

    private void Start()
    {
        
    }
}
[CreateAssetMenu(fileName = "DummyAbility", menuName = "ScriptableObjects/DummyAbilityObject", order = 2)]
public class DummyAbility : ScriptableObject
{

    public string keybind;

    public Texture2D UIIcon;

    public float cooldown;

    public bool ready;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}