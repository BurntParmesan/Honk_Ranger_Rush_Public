// File Created: 25/01/2026
// Author: Felix Turgeon
// A small controller to display the application version on the alpha message overlay
//

using UnityEngine;
using UnityEngine.UIElements;

public class AlphaOverlayMessageController : MonoBehaviour
{

    private UIDocument OverlayUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (TryGetComponent<UIDocument>(out OverlayUI))
        {
            Label verText = OverlayUI.rootVisualElement.Q("VersionNumber") as Label;
            if (verText != null)
            {
                verText.text = Application.version;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
