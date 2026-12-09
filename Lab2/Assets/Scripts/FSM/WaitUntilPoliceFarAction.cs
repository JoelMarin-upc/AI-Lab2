using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaitUntilPoliceFarAction", story: "Wait until [Police] is farther than [Distance] from [Agent]", category: "Action", id: "d69d53ba66f3e44c639d8480e873520c")]
public partial class WaitUntilPoliceFarAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> Distance;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    protected override Status OnUpdate()
    {
        if (Police.Value == null || Agent.Value == null) return Status.Running;
        float d = Vector3.Distance(Police.Value.transform.position, Agent.Value.transform.position);
        return d > Distance.Value ? Status.Success : Status.Running;
    }
}

