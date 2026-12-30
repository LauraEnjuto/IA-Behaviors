/// <summary>
/// One state of the State Driven brain.
/// Each state knows what to do and which state comes next.
/// </summary>
public abstract class BirdState
{
    /// <summary>
    /// Runs once per frame while this is the current state.
    /// </summary>
    public abstract void Execute(PatrolStateDriven agent);
}
