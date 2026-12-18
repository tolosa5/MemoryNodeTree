using UnityEngine;

public class DebugMemory : MonoBehaviour
{
    [SerializeField] private GameEventBus eventBus;
    [SerializeField] private MemoryFact fact;
    
    public void AddFact()
    {
        eventBus.Raise(new OnDropMemoryFact(fact));
    }
    
    public void TakeDecisionB()
    {
        eventBus.Raise(new OnTakeDecision(RunDecisions.B));
    }
    
    public void TakeDecisionC()
    {
        eventBus.Raise(new OnTakeDecision(RunDecisions.C));
    }
    
    public void CompleteNode()
    {
        eventBus.Raise(new OnCompletedNode(MemoryNodeTree.Instance.GetCurrentRun().currentNodeId));
    }
}
