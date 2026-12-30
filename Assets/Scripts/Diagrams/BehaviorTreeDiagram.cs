using System.Collections.Generic;
using BehaviorTrees;
using UnityEngine;

/// <summary>
/// Shows the Behavior Tree brain: the nodes visited in this frame,
/// and which of them answered no.
/// </summary>
public class BehaviorTreeDiagram : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Brain to show.")]
    [SerializeField] private BehaviorTree brain;

    [Tooltip("One box per node, from top to bottom and left to right, branch by branch.")]
    [SerializeField] private DiagramBox[] nodeBoxes;

    #endregion

    #region Private Fields

    private readonly List<Node> nodes = new List<Node>();

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        brain.Root.AddBranchTo(nodes);
    }

    private void LateUpdate()
    {
        for (int i = 0; i < nodeBoxes.Length; i++) nodeBoxes[i].Show(GetLook(nodes[i]));
    }

    #endregion

    #region Private Methods

    private static DiagramBox.Look GetLook(Node node)
    {
        if (node.LastEvaluatedFrame != Time.frameCount) return DiagramBox.Look.Idle;
        return node.LastState == NodeState.Failure ? DiagramBox.Look.Failed : DiagramBox.Look.Active;
    }

    #endregion
}
