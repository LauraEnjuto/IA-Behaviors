namespace BehaviorTrees
{
    /// <summary>
    /// Runs all its children every frame, and fails as soon as one fails.
    /// Good for "check something, then act".
    /// </summary>
    public class Sequence : Node
    {
        public Sequence(params Node[] childNodes) : base(childNodes) { }

        protected override NodeState Run()
        {
            bool isAnyChildRunning = false;

            foreach (Node child in children)
            {
                NodeState childState = child.Evaluate();
                if (childState == NodeState.Failure) return NodeState.Failure;
                if (childState == NodeState.Running) isAnyChildRunning = true;
            }

            return isAnyChildRunning ? NodeState.Running : NodeState.Success;
        }
    }
}
