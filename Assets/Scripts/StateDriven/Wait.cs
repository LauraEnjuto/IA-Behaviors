using UnityEngine;

/// <summary>
/// Looks around for a moment, then goes back to patrol.
/// </summary>
public class Wait : BirdState
{
    private float waitedSeconds;

    public override void Execute(PatrolStateDriven agent)
    {
        if (agent.Body.CanSeePlayer())
        {
            agent.ChangeState(new Looking());
            return;
        }

        agent.Body.LookAround();
        waitedSeconds += Time.deltaTime;
        if (waitedSeconds >= agent.Body.WaitSeconds) agent.ChangeState(new Patrol());
    }
}
