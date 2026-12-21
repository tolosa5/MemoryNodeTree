using System;
using System.Collections.Generic;

[Serializable]
public class GameData
{
    //Tipos simples para que json los pueda serializar
    public List<string> saveNodesIds;
    public List<string> saveFactsIds;
    
    public string currentNodeId;
    public string runDecision;
    public List<string> runCompletedNodesIds;
    
    //Todo: meter las cosas del nodo/nivel actual, como posiciones, que cosas se han recogido y completado etc
}