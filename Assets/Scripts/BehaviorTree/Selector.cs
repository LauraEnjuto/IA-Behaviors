namespace BehaviorTrees
{
    /// <summary>
    /// Tries its children in order of priority and stops at the first that works.
    /// </summary>
    public class Selector : Node
    {
        public Selector(params Node[] childNodes) : base(childNodes) { }

        protected override NodeState Run()
        {
            for (int i = 0; i < children.Count; i++)
            {
                NodeState childState = children[i].Evaluate();
                if (childState == NodeState.Failure) continue;

                ResetChildrenAfter(i);
                return childState;
            }

            return NodeState.Failure;
        }

        private void ResetChildrenAfter(int activeIndex)
        {
            for (int i = activeIndex + 1; i < children.Count; i++) children[i].Reset();
        }
    }
}
