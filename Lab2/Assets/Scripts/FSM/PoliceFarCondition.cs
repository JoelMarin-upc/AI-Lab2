using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(
    name: "Police Is Far",
    story: "[Police] is farther than [Distance] from [Agent]",
    category: "Conditions")]
public partial class PoliceFarCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> Distance;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    public override bool IsTrue()
    {
        if (Police.Value == null || Agent.Value == null) return false;
        return Vector3.Distance(Police.Value.transform.position, Agent.Value.transform.position) > Distance.Value;
    }
}