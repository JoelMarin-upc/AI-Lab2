using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find Nearest Refuge", story: "[Agent] picks nearest of [Refuges] into [Target]", category: "Action", id: "5eb71074e8ea23908cd4a3b47c54e777")]
public partial class FindNearestRefugeAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<System.Collections.Generic.List<GameObject>> Refuges;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        GameObject best = null; float bestD = float.MaxValue;
        foreach (var r in Refuges.Value)
        {
            float d = (r.transform.position - Agent.Value.transform.position).sqrMagnitude;
            if (d < bestD) { 
                bestD = d; 
                best = r; 
            }
        }
        if (best == null) return Status.Failure;
        Target.Value = best;
        return Status.Success;
    }
}