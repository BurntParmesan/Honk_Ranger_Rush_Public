using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/OnInit")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "OnInit", message: "Agent is Initialized", category: "Events", id: "add1294531ff2dc2ec700caea27d0786")]
public sealed partial class OnInit : EventChannel<bool> { }

