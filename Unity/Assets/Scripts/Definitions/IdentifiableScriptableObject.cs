// File Created: 22/01/2026
// Author: Felix Turgeon
// A scriptable object with an ID. Hence the name

using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "IdentifiableScriptableObject", menuName = "Scriptable Objects/IdentifiableScriptableObject")]
public class IdentifiableScriptableObject : ScriptableObject
{
    public string ID;
    private void OnValidate()
    {
#if UNITY_EDITOR
        if (ID == "")
        {
            ID = GUID.Generate().ToString();
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
