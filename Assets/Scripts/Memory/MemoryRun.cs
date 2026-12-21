using System;
using System.Collections.Generic;
using UnityEngine;

//Las diferentes decisiones que puedes tomar
public enum RunDecisions
{
    A,
    B,
    C
};

public class MemoryRun : IDataPersistence
{
    public string currentNodeId;
    private GameEventBus eventBus;
    //las cosas que aprendes no se confirman hasta que completas el nodo, por lo que se guardan en pendingFacts
    public List<MemoryFact> pendingFacts = new();
    //la ultima decision que tomaste, se usa para determinar a que nodo ir en caso de que haya una bifurcacion
    public RunDecisions runDecision;
    public List<MemoryNode> completedNodes = new();
    
    public MemoryRun(string startNodeId, GameEventBus eventBus)
    {
        this.eventBus = eventBus;
        
        currentNodeId = startNodeId;
        MemoryNodeTree.Instance.GetNodeById(currentNodeId).EnterNode(this.eventBus);
        
        eventBus.Raise(new OnLoadLevel(currentNodeId));
        
        this.eventBus.Subscribe<OnCompletedNode>(NodeCompleted);
        this.eventBus.Subscribe<OnDropMemoryFact>(AddFact);
        this.eventBus.Subscribe<OnTakeDecision>(TakeDecision);
    }
    
    private void AddFact(OnDropMemoryFact ev)
    {
        pendingFacts.Add(ev.memoryFact);
        Debug.Log("Fact added to pendingFacts: " + ev.memoryFact.name);
    }
    
    private void TakeDecision(OnTakeDecision ev) => runDecision = ev.decision;

    private void NodeCompleted(OnCompletedNode ev)
    {
        //aun por decidir si esta funcion la llama un evento desde el nodo
        //o si la llama el run y el evento llegar a memoryNodeTree, quiza ambos rollo cadena?
        completedNodes.Add(MemoryNodeTree.Instance.GetNodeById(currentNodeId));
        Debug.Log("Node completed: " + MemoryNodeTree.Instance.GetNodeById(currentNodeId));
        
        if (MemoryNodeTree.Instance.IsEnding(currentNodeId))
        {
            CompleteRun();
            return;
        }
        
        ProgressToNode(GetNextNodeId());
        eventBus.Raise(new OnLoadLevel(currentNodeId));
    }
    
    private string GetNextNodeId()
    {
        foreach (var edge in MemoryNodeTree.Instance.GetOutgoing(currentNodeId))
        {
            //si es un caso de avance lineal y ya, pues va al siguiente
            if (edge.RequiredFact == null || MemoryNodeTree.Instance.GetConfirmedFacts().Contains(edge.RequiredFact) && 
                !MemoryNodeTree.Instance.IsBranching(currentNodeId))
            {
                return edge.ToNode.Id;
            }
            
            //si es bifurcacion, busca de los nodos posibles el que tenga la decision que tomaste
            if (edge.RequiredFact == null || MemoryNodeTree.Instance.GetConfirmedFacts().Contains(edge.RequiredFact) && 
                     MemoryNodeTree.Instance.IsBranching(currentNodeId))
            {
                MemoryEdge branchingEdge = MemoryNodeTree.Instance.GetOutgoing(currentNodeId).
                    Find(e => e.BranchDecision == runDecision);
                
                if (branchingEdge != null)
                    return branchingEdge.ToNode.Id;
            }
        }

        return null;
    }
    
    private void ProgressToNode(string nodeId)
    {
        currentNodeId = nodeId;
        //Se llama al EnterNode del nodo que esta activo para sus suscripciones
        MemoryNodeTree.Instance.GetNodeById(currentNodeId).EnterNode(eventBus);
    }

    private void CompleteRun()
    {
        eventBus.Raise(new OnCompletedRun(this));
        //Deberia aqui llamarse al clear del eventbus?
        
        eventBus.Unsubscribe<OnCompletedNode>(NodeCompleted);
        eventBus.Unsubscribe<OnDropMemoryFact>(AddFact);
        eventBus.Unsubscribe<OnTakeDecision>(TakeDecision);
        
    }
    
    public void SaveData(ref GameData data)
    {
        data.currentNodeId = currentNodeId;
        data.runDecision = runDecision.ToString();
        data.runCompletedNodesIds = completedNodes.ConvertAll(n => n.Id);
    }

    public void LoadData(GameData data)
    {
        currentNodeId = data.currentNodeId;
        runDecision = (RunDecisions)Enum.Parse(typeof(RunDecisions), data.runDecision);
        completedNodes = data.runCompletedNodesIds.ConvertAll(MemoryNodeTree.Instance.GetNodeById);
    }
}