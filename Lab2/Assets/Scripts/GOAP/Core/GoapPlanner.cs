using System.Collections.Generic;

namespace GOAP
{
    public static class GoapPlanner
    {
        class Node
        {
            public Fact State;
            public Node Parent;
            public GoapAction Action;
            public float G;
        }

        public static List<GoapAction> Plan(Fact start, Fact goal, IReadOnlyList<GoapAction> actions)
        {
            var open = new List<Node> { new Node { State = start } };
            var closed = new HashSet<Fact>();

            while (open.Count > 0)
            {
                int best = 0;
                for (int i = 1; i < open.Count; i++) if (open[i].G < open[best].G) best = i;

                Node n = open[best];
                open.RemoveAt(best);

                if (n.State.Has(goal)) return Build(n);
                if (!closed.Add(n.State)) continue;

                foreach (var a in actions)
                {
                    if (!a.CanApply(n.State)) continue;
                    Fact next = a.Apply(n.State);
                    if (closed.Contains(next)) continue;
                    open.Add(new Node { State = next, Parent = n, Action = a, G = n.G + a.Cost });
                }
            }
            return null;
        }

        static List<GoapAction> Build(Node n)
        {
            var plan = new List<GoapAction>();
            for (; n.Parent != null; n = n.Parent) plan.Add(n.Action);
            plan.Reverse();
            return plan;
        }

        public static string Describe(List<GoapAction> plan) => plan == null ? "no plan" : plan.Count == 0 ? "goal already satisfied" : string.Join(" -> ", plan);
    }
}