using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VisualNodeTree : MonoBehaviour
{
    [SerializeField] private Image[] nodeImages;
    private Dictionary<string, Image> nodeImageToId = new();
    [SerializeField] private TextMeshProUGUI displayedNodeText;
    
    [SerializeField] private Sprite[] nodeSpriteOptions;
    [SerializeField] private Sprite nodeDefaultSprite;
    private Dictionary<MemoryNode.NodeType, Sprite> nodeSpriteToType = new();
    
    public void Initialize(List<MemoryNode> nodes)
    {
        //Aqui se llenan los diccionarios, faltan probar
        //cosas con esto pero de momento estara bien asi
        for (int i = 0; i < nodes.Count; i++)
        {
            nodeImageToId[nodes[i].Id] = nodeImages[i];
            nodeSpriteToType[nodes[i].ThisNodeType] = nodeSpriteOptions[(int)nodes[i].ThisNodeType];
            //Y esto da el sprite que le corresponde a cada imagen
            nodeImages[i].sprite = nodes[i].IsLocked ? nodeDefaultSprite : nodeSpriteToType[nodes[i].ThisNodeType];
        }
    }
    
    public void UpdateNodeVisuals(string nodeId, bool isLocked)
    {
        if (nodeImageToId.TryGetValue(nodeId, out Image nodeImage))
        {
            // Actualiza el sprite de la imagen del nodo
            nodeImage.sprite = isLocked ? nodeDefaultSprite : nodeSpriteToType[MemoryNodeTree.Instance.GetNodeById(nodeId).ThisNodeType];
            nodeImages[Array.IndexOf(nodeImages, nodeImage)] = nodeImage;
        }
    }
}
