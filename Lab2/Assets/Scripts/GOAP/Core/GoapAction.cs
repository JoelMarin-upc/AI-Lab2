namespace GOAP
{
    public abstract class GoapAction
    {
        public readonly string Name;
        public readonly float Cost;
        public readonly Fact Pre, Add, Remove;

        protected GoapAction(string name, float cost, Fact pre, Fact add, Fact remove = Fact.None)
        {
            Name = name;
            Cost = cost;
            Pre = pre;
            Add = add;
            Remove = remove;
        }

        public bool CanApply(Fact state) => state.Has(Pre);
        public Fact Apply(Fact state) => (state | Add) & ~Remove;

        public virtual void Begin(ThiefContext ctx) { }
        public abstract ActionStatus Tick(ThiefContext ctx);
        public virtual void Cancel(ThiefContext ctx) => ctx.Stop();

        public override string ToString() => Name;
    } 
}