using UnityEngine;
using UnityEngine.AI;

namespace GOAP
{
    public enum PathProgress { Moving, Arrived, Blocked }

    public class ThiefContext
    {
        public GameObject Self;
        public NavMeshAgent Agent;
        public GameObject Key, Tool, Treasure, DoorPoint, DoorBlocker;
        public Fact State;

        public float ArriveDistance = 0.6f;
        public float BlockedTimeout = 0.5f;

        Vector3 destination;
        float startTime;
        bool retried;

        public ThiefContext(GameObject self)
        {
            Self = self;
            Agent = self != null ? self.GetComponent<NavMeshAgent>() : null;
        }

        public void MoveTo(Vector3 position)
        {
            destination = position;
            startTime = Time.time;
            retried = false;
            if (Agent != null && Agent.isOnNavMesh)
            {
                Agent.isStopped = false;
                Agent.SetDestination(position);
            }
        }

        public PathProgress Progress()
        {
            if (Agent == null || !Agent.isOnNavMesh) return PathProgress.Blocked;
            if (Agent.pathPending) return PathProgress.Moving;

            if (Agent.pathStatus != NavMeshPathStatus.PathComplete)
            {
                float t = Time.time - startTime;
                if (t > BlockedTimeout) return PathProgress.Blocked;
                if (!retried && t > BlockedTimeout * 0.5f)
                {
                    retried = true;
                    Agent.SetDestination(destination);
                }
                return PathProgress.Moving;
            }

            float arrive = Mathf.Max(Agent.stoppingDistance, ArriveDistance);
            return Agent.remainingDistance <= arrive ? PathProgress.Arrived : PathProgress.Moving;
        }

        public void Stop()
        {
            if (Agent != null && Agent.isOnNavMesh) Agent.ResetPath();
        }

        public bool TryOpenDoor()
        {
            if (State.Has(Fact.DoorOpen)) return true;
            if (DoorBlocker == null || !(State.Has(Fact.HasKey) || State.Has(Fact.HasTool))) return false;
            DoorBlocker.SetActive(false);
            return true;
        }
    }
}