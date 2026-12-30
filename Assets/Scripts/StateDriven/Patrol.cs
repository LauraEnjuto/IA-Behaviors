/// <summary>
/// Walks to the current waypoint, then waits there.
/// </summary>
public class Patrol : BirdState
{
    public override void Execute(PatrolStateDriven agent)
    {
        if (agent.Body.CanSeePlayer())
        {
            agent.ChangeState(new Looking());
            return;
        }

        if (agent.Body.MoveToWaypoint()) agent.ChangeState(new Wait());
    }
}
