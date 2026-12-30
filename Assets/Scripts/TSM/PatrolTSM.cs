using UnityEngine;

/// <summary>
/// Brain 1: a state machine made with an enum, a switch and a timer.
/// Everything is in one place, but it grows with every new state.
/// </summary>
[RequireComponent(typeof(BirdBody))]
public class PatrolTSM : MonoBehaviour
{
    #region Private Fields

    private BirdBody body;
    private State state = State.Patrol;
    private float waitedSeconds;

    #endregion

    #region Properties

    public enum State { Patrol, Wait, Looking }

    public State CurrentState => state;
    public float WaitProgress => state == State.Wait ? Mathf.Clamp01(waitedSeconds / body.WaitSeconds) : 0f;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        body = GetComponent<BirdBody>();
    }

    private void Update()
    {
        switch (state)
        {
            case State.Patrol:
                UpdatePatrol();
                break;
            case State.Wait:
                UpdateWait();
                break;
            case State.Looking:
                UpdateLooking();
                break;
        }
    }

    #endregion

    #region Private Methods

    private void UpdatePatrol()
    {
        if (body.CanSeePlayer())
        {
            state = State.Looking;
            return;
        }

        if (!body.MoveToWaypoint()) return;
        waitedSeconds = 0f;
        state = State.Wait;
    }

    private void UpdateWait()
    {
        if (body.CanSeePlayer())
        {
            state = State.Looking;
            return;
        }

        body.LookAround();
        waitedSeconds += Time.deltaTime;
        if (waitedSeconds >= body.WaitSeconds) state = State.Patrol;
    }

    private void UpdateLooking()
    {
        if (!body.CanSeePlayer())
        {
            state = State.Patrol;
            return;
        }

        body.LookAtPlayer();
    }

    #endregion
}
