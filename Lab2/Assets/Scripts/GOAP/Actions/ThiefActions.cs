using GOAP;
using System.Collections.Generic;
using UnityEngine;

namespace GOAP
{
    public sealed class GetKeyAction : MoveThenActAction
    {
        public GetKeyAction() : base("GetKey", 1f, Fact.KeyAvailable, Fact.HasKey, Fact.KeyAvailable) { }
        protected override GameObject Destination(ThiefContext c) => c.Key;
        protected override bool Act(ThiefContext c) { c.Key.SetActive(false); return true; }
    }

    public sealed class GetToolAction : MoveThenActAction
    {
        public GetToolAction() : base("GetTool", 2f, Fact.ToolAvailable, Fact.HasTool, Fact.ToolAvailable) { }
        protected override GameObject Destination(ThiefContext c) => c.Tool;
        protected override bool Act(ThiefContext c) { c.Tool.SetActive(false); return true; }
    }

    public sealed class OpenDoorWithKeyAction : MoveThenActAction
    {
        public OpenDoorWithKeyAction() : base("OpenDoorWithKey", 1f, Fact.HasKey, Fact.DoorOpen) { }
        protected override GameObject Destination(ThiefContext c) => c.DoorPoint;
        protected override bool Act(ThiefContext c) => c.TryOpenDoor();
    }

    public sealed class OpenDoorWithToolAction : MoveThenActAction
    {
        public OpenDoorWithToolAction() : base("OpenDoorWithTool", 3f, Fact.HasTool, Fact.DoorOpen) { }
        protected override GameObject Destination(ThiefContext c) => c.DoorPoint;
        protected override bool Act(ThiefContext c) => c.TryOpenDoor();
    }

    public sealed class GetTreasureAction : MoveThenActAction
    {
        public GetTreasureAction() : base("GetTreasure", 1f, Fact.DoorOpen, Fact.HasTreasure) { }
        protected override GameObject Destination(ThiefContext c) => c.Treasure;
        protected override bool Act(ThiefContext c) { c.Treasure.SetActive(false); return true; }
    }

    public static class ThiefActions
    {
        public static List<GoapAction> Create() => new()
        {
            new GetKeyAction(),
            new GetToolAction(),
            new OpenDoorWithKeyAction(),
            new OpenDoorWithToolAction(),
            new GetTreasureAction(),
        };
    } 
}