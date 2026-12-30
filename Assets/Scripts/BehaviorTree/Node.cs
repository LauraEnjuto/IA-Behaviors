using System.Collections.Generic;
using UnityEngine;

namespace BehaviorTrees
{
    public enum NodeState
    {
        Running,
        Success,
        Failure
    }

    /// <summary>
    /// Base of every node in the tree.
    /// Nodes can share data through SetData and GetData.
    /// </summary>
    public abstract class Node
    {
        #region Private Fields

        protected readonly List<Node> children = new List<Node>();

        private readonly Dictionary<string, object> sharedData = new Dictionary<string, object>();
        private Node parent;

        #endregion

        #region Properties

        public NodeState LastState { get; private set; }
        public int LastEvaluatedFrame { get; private set; } = -1;

        #endregion

        #region Public API

        protected Node(params Node[] childNodes)
        {
            foreach (Node child in childNodes)
            {
                child.parent = this;
                children.Add(child);
            }
        }

        /// <summary>
        /// Runs the node for one frame, remembers the result and returns it.
        /// </summary>
        public NodeState Evaluate()
        {
            LastState = Run();
            LastEvaluatedFrame = Time.frameCount;
            return LastState;
        }

        /// <summary>
        /// Adds this node and its descendants to a list, from top to bottom and left to right.
        /// </summary>
        public void AddBranchTo(List<Node> nodes)
        {
            nodes.Add(this);
            foreach (Node child in children) child.AddBranchTo(nodes);
        }

        /// <summary>
        /// Forgets any progress. Called when a more important branch takes over.
        /// </summary>
        public virtual void Reset()
        {
            foreach (Node child in children) child.Reset();
        }

        /// <summary>
        /// Stores a value that this node and its descendants can read.
        /// </summary>
        public void SetData(string key, object value)
        {
            sharedData[key] = value;
        }

        /// <summary>
        /// Finds a value in this node or its ancestors. Null when missing.
        /// </summary>
        public object GetData(string key)
        {
            if (sharedData.TryGetValue(key, out object value)) return value;
            return parent?.GetData(key);
        }

        /// <summary>
        /// Removes a value from this node or its closest ancestor that has it.
        /// </summary>
        public bool ClearData(string key)
        {
            if (sharedData.Remove(key)) return true;
            return parent != null && parent.ClearData(key);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// What the node does. Each kind of node writes its own.
        /// </summary>
        protected abstract NodeState Run();

        #endregion
    }
}
