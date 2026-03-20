// File created: 09/03/2026:
// Author: Felix Turgeon
// Handles AOE attack presentation information

using UnityEngine;
using UnityEngine.VFX;

[CreateAssetMenu(fileName = "AOEPresentationData", menuName = "Scriptable Objects/AOEPresentationData")]
public class AOEPresentationData : ScriptableObject
{
    public EAOEWarningType WarningType;
    public VisualEffectAsset ActiveEffect;
    public VisualEffectAsset ChargeUpEffect;
    public Texture2D FallingWarningTexture;
    public float FallingWarningScaleOverTime;
    public GameObject fallingObjPrefab;
    public Vector3 fallingObjStartingOffset;
    public GameObject GroundHazard;
}

public enum EAOEWarningType
{
    None,
    Burst,
    Falling
}
