using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelHandler : MonoBehaviour
{
    public static LevelHandler instance;
    
    [SerializeField] private GameEventBus eventBus;
    
    [Tooltip("Debe seguir el orden de los nodos en MemoryNodeTree, ya que se asocia cada nodo con un LevelData")]
    [SerializeField] private LevelData[] levels;
    
    private Dictionary<string, LevelData> nodeIdToLevelData = new();

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this);
        
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        eventBus.Subscribe<OnLoadLevel>(LoadLevel);
        for (int i = 0; i < levels.Length; i++)
        {
            nodeIdToLevelData.Add(MemoryNodeTree.Instance.Nodes[i].Id, levels[i]);
        }
    }

    private void LoadLevel(OnLoadLevel ev)
    {
        nodeIdToLevelData[ev.levelId].LoadLevel();
    }

    //Al completar un nivel se avisa al nodo. El nodo se completa y pasa su informacion a memory run.
    //Quiza podria unirse level y nodo pero de momento lo dejo separado
    public void LevelCompleted(LevelData levelData)
    {
        eventBus.Raise(new OnCompletedLevel(levelData));
    }

    private void OnDisable()
    {
        eventBus.Unsubscribe<OnLoadLevel>(LoadLevel);
    }
}
