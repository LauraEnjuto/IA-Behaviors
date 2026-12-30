using BehaviorTrees;

/// <summary>
/// Action: walks to the current waypoint and succeeds on arrival.
/// </summary>
public class TaskPatrol : Node
{
    private readonly BirdBody body;

    public TaskPatrol(BirdBody body)
    {
        this.body = body;
    }

    protected override NodeState Run()
    {
        return body.MoveToWaypoint() ? NodeState.Success : NodeState.Running;
    }
}
