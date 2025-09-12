using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Events;
using Mono.Cecil;
// File Created: 12/09/2025
// Author: Félix Turgeon
// Handles events to and from the GameUI UI Document.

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
        if (Time.fixedTime > 5 && !Sent)
        {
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

    //temporary event initialization, remove once events are moved
    public bool Sent = false;
    void Awake()
    {
        OnHealthChanged = new UnityEvent<float, float>();
        OnStaminaChanged = new UnityEvent<float, float>();
        OnMaxHealthChanged = new UnityEvent<float>();
        OnMaxStaminaChanged = new UnityEvent<float>();
    }

}
