using System;

namespace GOAP
{
    [Flags]
    public enum Fact
    {
        None = 0,
        HasKey = 1 << 0,
        HasTool = 1 << 1,
        HasTreasure = 1 << 2,
        DoorOpen = 1 << 3,
        KeyAvailable = 1 << 4,
        ToolAvailable = 1 << 5
    }

    public static class FactExtensions
    {
        public static bool Has(this Fact state, Fact required) => (state & required) == required;
    } 
}