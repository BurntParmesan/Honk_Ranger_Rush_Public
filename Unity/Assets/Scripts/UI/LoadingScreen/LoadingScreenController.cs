using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UIElements;
// File Created: 17/10/2025
// Author: Félix Turgeon
// Handles the UI for the loading screen

public class LoadingScreenController : MonoBehaviour
{
    private UIDocument LoadingBarUI;
    private VisualElement LoadingBarMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnEnable()
    {
        if (TryGetComponent<UIDocument>(out LoadingBarUI))
        {
            LoadingBarMask = LoadingBarUI.rootVisualElement.Q("Mask");
        }
    }
    public void SetLoadingOperation(AsyncOperation op)
    {
        LoadingBarMask.dataSource = op;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
