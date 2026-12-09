using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(
    name: "Police Is Near",
    story: "[Police] is closer than [Distance] to [Agent]",
    category: "Conditions")]
public partial class PoliceNearCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> Distance;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    public override bool IsTrue()
    {
        if (Police.Value == null || Agent.Value == null) return true;
        return Vector3.Distance(Police.Value.transform.position, Agent.Value.transform.position) < Distance.Value;
    }
}