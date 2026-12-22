using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class MemoryNodeTree : MonoBehaviour, IDataPersistence
{
    public static MemoryNodeTree Instance { get; private set; }
    [SerializeField] private GameEventBus eventBus;
    private VisualNodeTree visualNodeTree;
    private MemoryRun currentRun;
    public string StartNodeId;
    
    [SerializeField] private List<MemoryNode> nodes = new();
    public List<MemoryNode> Nodes => nodes;
    [SerializeField] private List<MemoryEdge> edges = new();
    [SerializeField] private List<MemoryFact> facts = new();
    
    private Dictionary<string, MemoryNode> nodeById;
    private Dictionary<string, MemoryFact> factById;
    private Dictionary<string, List<MemoryEdge>> outgoing, incoming;
    private Dictionary<string, List<MemoryEdge>> edgesByFact;
    private List<MemoryFact> confirmedFacts = new();
    private List<MemoryNode> completedNodes = new();

    public MemoryNode GetNodeById(string nodeId) => nodeById[nodeId];
    public MemoryFact GetFactById(string factId) => factById[factId];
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
        visualNodeTree = GetComponent<VisualNodeTree>();
        visualNodeTree.Initialize(nodes);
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
            
            outgoing[node.Id] = new List<MemoryEdge>();
            outgoing[node.Id].AddRange(edges.Where(e => e.FromNode.Id == node.Id));
            
            incoming[node.Id] = new List<MemoryEdge>();
            incoming[node.Id].AddRange(edges.Where(e => e.ToNode.Id == node.Id));
        }

        foreach (var fact in facts)
        {
            factById[fact.Id] = fact;
        }

        //Debug
        foreach (var node in nodes)
        {
            foreach (var outgoingEdge in outgoing[node.Id])
            {
                Debug.Log($"Node {node.Id} has outgoing edge to {outgoingEdge.ToNode.Id}");
            }
        }

        foreach (var edge in edges)
        {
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
            {
                completedNodes.Add(node);
                foreach (var completedNode in completedRun.completedNodes)
                {
                    //Se actualiza el sprite de los nodos que se hayan completado en la visualizacion del arbol de nodos
                    visualNodeTree.UpdateNodeVisuals(completedNode.Id, false);
                }
            }
        }
        
        Debug.Log("Completed run, confirmed facts: " + string.Join(", ", confirmedFacts.ConvertAll(f => f.name)));
    }
    
    public void SaveData(ref GameData data)
    {
        //Hay que convertir las cosas a guardar en tipos simples
        
        data.saveNodesIds = completedNodes.ConvertAll(n => n.Id);
        data.saveFactsIds = confirmedFacts.ConvertAll(f => f.Id);
    }

    public void LoadData(GameData data)
    {
        //Y aqui que pasar de los simples a los que se usa
        
        completedNodes = data.saveNodesIds.ConvertAll(GetNodeById);
        confirmedFacts = data.saveFactsIds.ConvertAll(GetFactById);
    }
}
