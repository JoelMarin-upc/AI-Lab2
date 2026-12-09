using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

public class ScenarioManager : MonoBehaviour
{
    [Serializable]
    public class Scenario
    {
        public string name = "S1";
        public bool doorOpen;
        public bool keyAvailable;
        public bool toolAvailable;
        public bool hasKey;
        public bool hasTool;
    }

    [Header("Scene references")]
    public GameObject thief;
    public Transform thiefStart;
    public GameObject doorBlocker, key, tool, treasure;

    [Header("Blackboard variable names (must match exactly)")]
    public string stateVar = "ThiefState";
    public string doorOpenVar = "DoorOpen";
    public string hasKeyVar = "HasKey";
    public string hasToolVar = "HasTool";
    public string hasTreasureVar = "HasTreasure";
    public string keyAvailableVar = "KeyAviable";
    public string toolAvailableVar = "ToolAviable";

    [Header("Scenarios")]
    public Scenario[] scenarios =
    {
        new Scenario { name = "S1 Door open",      doorOpen = true },
        new Scenario { name = "S2 Key reachable",  keyAvailable = true },
        new Scenario { name = "S3 Only tool",      toolAvailable = true },
        new Scenario { name = "S4 Nothing works" }
    };

    BehaviorGraphAgent agent;

    void Awake()
    {
        agent = thief.GetComponent<BehaviorGraphAgent>();
        if (agent == null)
            Debug.LogError("ScenarioManager: the Thief has no Behavior Agent component.", this);
    }

    public void Apply(int index)
    {
        if (index < 0 || index >= scenarios.Length) return;
        var s = scenarios[index];

        // Scene objects
        doorBlocker.SetActive(!s.doorOpen);
        key.SetActive(s.keyAvailable && !s.hasKey);
        tool.SetActive(s.toolAvailable && !s.hasTool);
        treasure.SetActive(true);

        // Put the thief back at its start
        var nav = thief.GetComponent<NavMeshAgent>();
        if (nav != null)
        {
            nav.Warp(thiefStart.position);
            nav.ResetPath();
        }

        // Blackboard
        agent.SetVariableValue(doorOpenVar, s.doorOpen);
        agent.SetVariableValue(keyAvailableVar, s.keyAvailable);
        agent.SetVariableValue(toolAvailableVar, s.toolAvailable);
        agent.SetVariableValue(hasKeyVar, s.hasKey);
        agent.SetVariableValue(hasToolVar, s.hasTool);
        agent.SetVariableValue(hasTreasureVar, false);
        agent.SetVariableValue(stateVar, ThiefState.Wander);

        agent.Restart();
    }

    void OnGUI()
    {
        for (int i = 0; i < scenarios.Length; i++)
            if (GUI.Button(new Rect(10, 10 + i * 35, 200, 30), scenarios[i].name))
            {
                Apply(i);
            }
    }
}