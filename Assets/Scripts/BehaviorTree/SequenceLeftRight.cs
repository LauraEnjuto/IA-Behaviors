namespace BehaviorTrees
{
    /// <summary>
    /// Runs one child at a time, from left to right, and remembers which one is next.
    /// Good for steps that take time, like "walk, then wait".
    /// </summary>
    public class SequenceLeftRight : Node
    {
        private int currentChildIndex;

        public SequenceLeftRight(params Node[] childNodes) : base(childNodes) { }

        protected override NodeState Run()
        {
            if (children.Count == 0) return NodeState.Success;

            NodeState childState = children[currentChildIndex].Evaluate();
            if (childState != NodeState.Success) return childState;

            currentChildIndex++;
            if (currentChildIndex < children.Count) return NodeState.Running;

            Reset();
            return NodeState.Success;
        }

        public override void Reset()
        {
            base.Reset();
            currentChildIndex = 0;
        }
    }
}
