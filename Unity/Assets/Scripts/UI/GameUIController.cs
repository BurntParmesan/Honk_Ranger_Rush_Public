using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Events;
using Mono.Cecil;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Search;
using UnityEditor.UIElements;
// File Created: 12/09/2025
// Author: Félix Turgeon
// Handles events to and from the GameUI UI Document.

// Ver. 0.01: 13/09/2025: AuthorName
// +Added support for abilities, using a temporary DummyAbility class

// Ver. 0.02: 13/09/2025: AuthorName
// +Added support for Area info, using a temporary DummyArea class
// +Slightly reworked abilities to support more bindings
public class GameUIController : MonoBehaviour
{
    private UIDocument GameUI;

    private ProgressBar HealthBar;
    private ProgressBar StaminaBar;

    private Label HealthBarValueText;
    private Label StaminaBarValueText;

    private Label HealthBarMaxValueText;
    private Label StaminaBarMaxValueText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    void OnEnable()
    {
        if(TryGetComponent<UIDocument>(out GameUI))
        {
            //configuring health bar
            HealthBar = (ProgressBar)GameUI.rootVisualElement.Q("HealthBar");
            HealthBarValueText = (Label)GameUI.rootVisualElement.Q("HealthBarValueText");
            HealthBarMaxValueText = (Label)GameUI.rootVisualElement.Q("HealthBarMaxValueText");
            OnHealthChanged.AddListener(HandleHealthChangedEvent);
            OnMaxHealthChanged.AddListener(HandleMaxHealthChangedEvent);
            OnHealthChanged.AddListener(HandleHealthChangedEvent);
            OnMaxHealthChanged.AddListener(HandleMaxHealthChangedEvent);

            //configuring stamina bar
            StaminaBar = (ProgressBar)GameUI.rootVisualElement.Q("StaminaBar");
            StaminaBarValueText = (Label)GameUI.rootVisualElement.Q("StaminaBarValueText");
            StaminaBarMaxValueText = (Label)GameUI.rootVisualElement.Q("StaminaBarMaxValueText");
            OnStaminaChanged.AddListener(HandleStaminaChangedEvent);
            OnMaxStaminaChanged.AddListener(HandleMaxStaminaChangedEvent);

            //Abilities

            var AbilitiesContainer = GameUI.rootVisualElement.Q("AbilitiesStatusContainer");

            ////this is temporary, will be replaced when I know more about how the player's abilities are detailed - FT
            ////currently only a binding for the keybind is set
            AbilitiesContainer.Q("SpecialAbility").dataSource = PlayerData.Abilities[0];
            AbilitiesContainer.Q("PhysicalAbility").dataSource = PlayerData.Abilities[1];
            AbilitiesContainer.Q("RangedAbility").dataSource = PlayerData.Abilities[2];
            AbilitiesContainer.Q("OtherAbility").dataSource = PlayerData.Abilities[3];


            //Top info bar
            var AreaLabel = GameUI.rootVisualElement.Q("AreaLabel");
            var LevelLabel = GameUI.rootVisualElement.Q("LevelLabel");

            LevelLabel.dataSource = AreaInfo;
            AreaLabel.dataSource = AreaInfo;

        }
        else
        {
            Debug.LogError("UI Document component could not be found.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        //Temporary, just here so events can be fired for testing
        if (Time.fixedTime > 1 && !Sent)
        {
            OnMaxHealthChanged.Invoke(HealthBar.highValue);
            OnMaxStaminaChanged.Invoke(StaminaBar.highValue);
            OnHealthChanged.Invoke(HealthBar.value, HealthBar.value - 5);
            OnStaminaChanged.Invoke(StaminaBar.value, StaminaBar.value - 10);
            Sent = true;
        }
    }

    void HandleHealthChangedEvent(float oldValue, float newValue)
    {
        HealthBar.value = newValue;
        HealthBarValueText.text = newValue.ToString();
    }
    void HandleMaxHealthChangedEvent(float newValue)
    {
        HealthBar.highValue = newValue;
        HealthBarMaxValueText.text = newValue.ToString();
    }

    void HandleStaminaChangedEvent(float oldValue, float newValue)
    {
        StaminaBar.value = newValue;
        StaminaBarValueText.text = newValue.ToString();
    }

    void HandleMaxStaminaChangedEvent(float newValue)
    {
        StaminaBar.highValue = newValue;
        StaminaBarMaxValueText.text = newValue.ToString();

    }

    //TEMPORARY I PROMISE
    //Below are events that are required for the user inteface to function
    //Until we have a good spot for these events, I'm placing them at the end of this file.
    //-Félix Turgeon

    //Event declarations

    /// <summary>
    /// Invoked whenever the player's health changes.
    /// Two parameters, one for the old value, and one for the current value.
    /// </summary>
    public UnityEvent<float, float> OnHealthChanged;

    /// <summary>
    /// Invoked whenever the player's maximum health changes.
    /// One parameter, for the new value.
    /// </summary>
    public UnityEvent<float> OnMaxHealthChanged;

    /// <summary>
    /// Invoked whenever the player's stamina changes.
    /// Two parameters, one for the old value, and one for the current value.
    /// </summary>
    public UnityEvent<float, float> OnStaminaChanged;

    /// <summary>
    /// Invoked whenever the player's maximum Stamina changes.
    /// One parameter, for the new value.
    /// </summary>
    public UnityEvent<float> OnMaxStaminaChanged;

    //temporary event initialization and data for binding, remove once other systems are configured
    public DummyPlayerData PlayerData;
    public DummyAreaInfo AreaInfo;

    public bool Sent = false;
    void Awake()
    {
        OnHealthChanged = new UnityEvent<float, float>();
        OnStaminaChanged = new UnityEvent<float, float>();
        OnMaxHealthChanged = new UnityEvent<float>();
        OnMaxStaminaChanged = new UnityEvent<float>();

        AreaInfo = GetComponent<DummyAreaInfo>();
        PlayerData = GetComponent<DummyPlayerData>();
    }

}
