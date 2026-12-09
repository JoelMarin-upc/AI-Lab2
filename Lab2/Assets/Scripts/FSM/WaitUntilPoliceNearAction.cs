using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Wait Until Police Near",
    story: "Wait until [Police] is closer than [Distance] to [Agent]",
    category: "Action")]
public partial class WaitUntilPoliceNearAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> Distance;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    protected override Status OnUpdate()
    {
        if (Police.Value == null || Agent.Value == null) return Status.Success;
        float d = Vector3.Distance(Police.Value.transform.position, Agent.Value.transform.position);
        return d < Distance.Value ? Status.Success : Status.Running;
    }
}