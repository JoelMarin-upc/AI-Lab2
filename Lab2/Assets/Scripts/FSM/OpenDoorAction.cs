using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "OpenDoor", story: "Open [DoorBlocker] using key [HasKey] or tool [HasTool], set [DoorOpen]", category: "Action", id: "f3bf0b0a1c3363bdb27e794cf47d039a")]
public partial class OpenDoorAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> DoorBlocker;
    [SerializeReference] public BlackboardVariable<bool> HasKey;
    [SerializeReference] public BlackboardVariable<bool> HasTool;
    [SerializeReference] public BlackboardVariable<bool> DoorOpen;

    protected override Status OnStart()
    {
        if (DoorOpen.Value) return Status.Success;
        if (DoorBlocker.Value == null || (!HasKey.Value && !HasTool.Value)) return Status.Failure;

        DoorBlocker.Value.SetActive(false);
        DoorOpen.Value = true;
        return Status.Success;
    }
}