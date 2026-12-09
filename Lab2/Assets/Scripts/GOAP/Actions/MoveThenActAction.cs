using UnityEngine;

namespace GOAP
{
    public abstract class MoveThenActAction : GoapAction
    {
        protected MoveThenActAction(string name, float cost, Fact pre, Fact add, Fact remove = Fact.None) : base(name, cost, pre, add, remove) { }

        protected abstract GameObject Destination(ThiefContext ctx);
        protected abstract bool Act(ThiefContext ctx);

        public override void Begin(ThiefContext ctx)
        {
            var dest = Destination(ctx);
            if (dest != null) ctx.MoveTo(dest.transform.position);
        }

        public override ActionStatus Tick(ThiefContext ctx)
        {
            if (Destination(ctx) == null) return ActionStatus.Failure;

            return ctx.Progress() switch
            {
                PathProgress.Moving => ActionStatus.Running,
                PathProgress.Blocked => ActionStatus.Failure,
                _ => Act(ctx) ? ActionStatus.Success : ActionStatus.Failure,
            };
        }
    }
}