using BehaviorTrees;

/// <summary>
/// Action: watches the player. It never ends by itself,
/// the range check before it decides when to stop.
/// </summary>
public class TaskLook : Node
{
    private readonly BirdBody body;

    public TaskLook(BirdBody body)
    {
        this.body = body;
    }

    protected override NodeState Run()
    {
        body.LookAtPlayer();
        return NodeState.Running;
    }
}
