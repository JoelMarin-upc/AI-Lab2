using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PoliceRoutine : MonoBehaviour
{
    [Header("Points")]
    public Transform guardPoint;
    public Transform awayPoint;

    [Header("Timing (seconds, random between x and y)")]
    public Vector2 guardTime = new Vector2(4f, 8f);
    public Vector2 awayTime = new Vector2(6f, 10f);

    [Header("Movement")]
    public float speed = 3.5f;

    NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
    }

    void Start()
    {
        if (guardPoint == null || awayPoint == null)
        {
            Debug.LogError("PoliceRoutine: assign guardPoint and awayPoint.", this);
            enabled = false;
            return;
        }
        StartCoroutine(Loop());
    }

    IEnumerator Loop()
    {
        while (true)
        {
            agent.SetDestination(guardPoint.position);
            yield return new WaitForSeconds(Random.Range(guardTime.x, guardTime.y));

            agent.SetDestination(awayPoint.position);
            yield return new WaitForSeconds(Random.Range(awayTime.x, awayTime.y));
        }
    }
}