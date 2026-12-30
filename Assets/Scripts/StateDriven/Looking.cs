/// <summary>
/// Watches the player until it leaves, then goes back to patrol.
/// </summary>
public class Looking : BirdState
{
    public override void Execute(PatrolStateDriven agent)
    {
        if (!agent.Body.CanSeePlayer())
        {
            agent.ChangeState(new Patrol());
            return;
        }

        agent.Body.LookAtPlayer();
    }
}
