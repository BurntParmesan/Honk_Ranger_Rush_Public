using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/OnActivate")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "OnActivate", message: "Agent is activated", category: "Events", id: "848a82d746437dd53e7fe0cfbead22e1")]
public sealed partial class OnActivate : EventChannel { }

