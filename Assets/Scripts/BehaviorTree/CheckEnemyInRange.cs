using BehaviorTrees;

/// <summary>
/// Condition: succeeds while the player is close enough to be seen.
/// </summary>
public class CheckEnemyInRange : Node
{
    private readonly BirdBody body;

    public CheckEnemyInRange(BirdBody body)
    {
        this.body = body;
    }

    protected override NodeState Run()
    {
        return body.CanSeePlayer() ? NodeState.Success : NodeState.Failure;
    }
}
