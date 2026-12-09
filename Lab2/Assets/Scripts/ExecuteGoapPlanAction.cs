using GOAP;
using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Execute GOAP Plan", story: "[Self] plans and steals [Treasure] at [Speed]", category: "Action", id: "a7c1e4f2b9d84e3f8a6b5c0d1e2f3a49")]
public partial class ExecuteGoapPlanAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Treasure;
    [SerializeReference] public BlackboardVariable<float> Speed;

    [SerializeReference] public BlackboardVariable<GameObject> Key;
    [SerializeReference] public BlackboardVariable<GameObject> Tool;
    [SerializeReference] public BlackboardVariable<GameObject> DoorPoint;
    [SerializeReference] public BlackboardVariable<GameObject> DoorBlocker;
    [SerializeReference] public BlackboardVariable<bool> HasKey;
    [SerializeReference] public BlackboardVariable<bool> HasTool;
    [SerializeReference] public BlackboardVariable<bool> HasTreasure;
    [SerializeReference] public BlackboardVariable<bool> DoorOpen;
    [SerializeReference] public BlackboardVariable<bool> KeyAvailable;
    [SerializeReference] public BlackboardVariable<bool> ToolAvailable;

    ThiefContext ctx;
    List<GoapAction> plan;
    GoapAction current;
    int index;

    protected override Status OnStart()
    {
        if (Self.Value == null) return Status.Failure;

        ctx = new ThiefContext(Self.Value)
        {
            Key = Key.Value,
            Tool = Tool.Value,
            Treasure = Treasure.Value,
            DoorPoint = DoorPoint.Value,
            DoorBlocker = DoorBlocker.Value,
            State = ReadState()
        };
        if (ctx.Agent == null) return Status.Failure;
        if (Speed.Value > 0f) ctx.Agent.speed = Speed.Value;

        plan = GoapPlanner.Plan(ctx.State, Fact.HasTreasure, ThiefActions.Create());
        Debug.Log($"[GOAP] start state: {ctx.State} | plan: {GoapPlanner.Describe(plan)}");

        if (plan == null) return Status.Failure;
        if (plan.Count == 0) return Status.Success;

        index = 0;
        StartCurrent();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        switch (current.Tick(ctx))
        {
            case ActionStatus.Running:
                return Status.Running;

            case ActionStatus.Failure:
                Debug.Log($"[GOAP] action failed: {current}");
                return Status.Failure;
        }

        ctx.State = current.Apply(ctx.State);
        WriteState(ctx.State);

        if (++index >= plan.Count) return Status.Success;
        StartCurrent();
        return Status.Running;
    }

    protected override void OnEnd()
    {
        current?.Cancel(ctx);
        current = null;
    }

    void StartCurrent()
    {
        current = plan[index];
        current.Begin(ctx);
    }

    Fact ReadState()
    {
        Fact s = Fact.None;
        if (HasKey.Value) s |= Fact.HasKey;
        if (HasTool.Value) s |= Fact.HasTool;
        if (HasTreasure.Value) s |= Fact.HasTreasure;
        if (DoorOpen.Value) s |= Fact.DoorOpen;
        if (KeyAvailable.Value) s |= Fact.KeyAvailable;
        if (ToolAvailable.Value) s |= Fact.ToolAvailable;
        return s;
    }

    void WriteState(Fact s)
    {
        HasKey.Value = s.Has(Fact.HasKey);
        HasTool.Value = s.Has(Fact.HasTool);
        HasTreasure.Value = s.Has(Fact.HasTreasure);
        DoorOpen.Value = s.Has(Fact.DoorOpen);
        KeyAvailable.Value = s.Has(Fact.KeyAvailable);
        ToolAvailable.Value = s.Has(Fact.ToolAvailable);
    }
}