using System.Collections.Generic;
using UnityEngine;

public class MemoryNodeTree : MonoBehaviour
{
    public static MemoryNodeTree Instance { get; private set; }
    [SerializeField] private GameEventBus eventBus;
    private MemoryRun currentRun;
    public string StartNodeId;
    
    [SerializeField] private List<MemoryNode> nodes = new();
    public List<MemoryNode> Nodes => nodes;
    [SerializeField] private List<MemoryEdge> edges = new();
    
    private Dictionary<string, MemoryNode> nodeById;
    private Dictionary<string, List<MemoryEdge>> outgoing, incoming;
    private Dictionary<string, List<MemoryEdge>> edgesByFact;
    private List<MemoryFact> confirmedFacts = new();
    private List<MemoryNode> completedNodes = new();

    public MemoryNode GetNodeById(string nodeId) => nodeById[nodeId];
    public List<MemoryEdge> GetOutgoing(string nodeId) => outgoing[nodeId];
    public List<MemoryEdge> GetIncoming(string nodeId) => incoming[nodeId];
    public List<MemoryFact> GetConfirmedFacts() => confirmedFacts;
    public bool IsBranching(string nodeId) => outgoing[nodeId].Count > 1;
    public bool IsEnding(string nodeId) => outgoing[nodeId].Count == 0;
    public MemoryRun GetCurrentRun() => currentRun;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;
    }

    private void Start()
    {
        BuildEdges();
    }

    private void BuildEdges()
    {
        nodeById = new Dictionary<string, MemoryNode>();
        outgoing = new Dictionary<string, List<MemoryEdge>>();
        incoming = new Dictionary<string, List<MemoryEdge>>();
        edgesByFact = new Dictionary<string, List<MemoryEdge>>();

        foreach (var node in nodes)
        {
            nodeById[node.Id] = node;
        }

        foreach (var edge in edges)
        {
            if (outgoing.ContainsKey(edge.FromNode.Id))
                outgoing[edge.FromNode.Id].Add(edge);
            else
            {
                outgoing[edge.FromNode.Id] = new List<MemoryEdge>();
                outgoing[edge.FromNode.Id].Add(edge);
            }

            if (incoming.ContainsKey(edge.FromNode.Id))
                incoming[edge.FromNode.Id].Add(edge);
            else
            {
                incoming[edge.FromNode.Id] = new List<MemoryEdge>();
                incoming[edge.FromNode.Id].Add(edge);
            }

            
            if (edge.RequiredFact != null)
            {
                if (!edgesByFact.ContainsKey(edge.RequiredFact.Id))
                {
                    edgesByFact[edge.RequiredFact.Id] = new List<MemoryEdge>();
                    edgesByFact[edge.RequiredFact.Id].Add(edge);
                }
            }
        }
    }
    
    public void StartNewRun()
    {
        currentRun = new MemoryRun(StartNodeId, eventBus);
        eventBus.Subscribe<OnCompletedRun>(CompletedRun);
    }

    private void CompletedRun(OnCompletedRun ev)
    {
        MemoryRun completedRun = currentRun;
        currentRun = null;
        foreach (var fact in completedRun.pendingFacts)
        {
            if (!confirmedFacts.Contains(fact))
                confirmedFacts.Add(fact);
        }

        foreach (var node in completedRun.completedNodes)
        {
            if (!completedNodes.Contains(node))
                completedNodes.Add(node);
        }
        
        Debug.Log("Completed run, confirmed facts: " + string.Join(", ", confirmedFacts.ConvertAll(f => f.name)));
    }
}
