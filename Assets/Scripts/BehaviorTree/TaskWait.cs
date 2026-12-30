using BehaviorTrees;
using UnityEngine;

/// <summary>
/// Action: looks around for a moment and succeeds when the time is over.
/// </summary>
public class TaskWait : Node
{
    private readonly BirdBody body;
    private float waitedSeconds;

    public TaskWait(BirdBody body)
    {
        this.body = body;
    }

    protected override NodeState Run()
    {
        body.LookAround();
        waitedSeconds += Time.deltaTime;
        return waitedSeconds >= body.WaitSeconds ? NodeState.Success : NodeState.Running;
    }

    public override void Reset()
    {
        waitedSeconds = 0f;
    }
}
