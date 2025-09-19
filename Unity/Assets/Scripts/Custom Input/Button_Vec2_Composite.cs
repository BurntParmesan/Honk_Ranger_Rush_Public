using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.Utilities;
#if UNITY_EDITOR
[InitializeOnLoad] // Automatically register in editor.
#endif



// File Created: 19/09/2025
// Author: Aimee Shields
// A custom composite input function that takes in both a button and a vec2
// input, and returns a Vec2. Made primarily to track mouse movements with a
// button pressed, but could have other applications.
//
// Ver. 0.01: 19/09/2025: Aimee Shields
// 
// 

[DisplayStringFormat("{firstPart}+{secondPart}")]
public class ButtonVec2Composite : MonoBehaviour
{

    // FROM UNITY API: INPUT BINDINGS
    // Each part binding is represented as a field of type int and annotated with
    // InputControlAttribute. Setting "layout" restricts the controls that
    // are made available for picking in the UI.
    //
    // On creation, the int value is set to an integer identifier for the binding
    // part. This identifier can read values from InputBindingCompositeContext.
    // See ReadValue() below.
    [InputControl(layout = "Button")]
    public int firstPart;

    [InputControl(layout = "Axis")]
    public int secondPart;
}
