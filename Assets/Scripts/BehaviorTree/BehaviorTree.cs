using UnityEngine;

namespace BehaviorTrees
{
    /// <summary>
    /// Builds a tree of nodes once and evaluates it from the root every frame.
    /// </summary>
    public abstract class BehaviorTree : MonoBehaviour
    {
        public Node Root { get; private set; }

        protected virtual void Awake()
        {
            Root = SetupTree();
        }

        private void Update()
        {
            Root.Evaluate();
        }

        protected abstract Node SetupTree();
    }
}
