using UnityEngine;

/// <summary>
/// Brain 2: a state machine where every state is its own class.
/// New states are added without touching this script.
/// </summary>
[RequireComponent(typeof(BirdBody))]
public class PatrolStateDriven : MonoBehaviour
{
    #region Properties

    public BirdBody Body { get; private set; }
    public BirdState CurrentState { get; private set; }

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        Body = GetComponent<BirdBody>();
        CurrentState = new Patrol();
    }

    private void Update()
    {
        CurrentState.Execute(this);
    }

    #endregion

    #region Public API

    /// <summary>
    /// Replaces the current state. The new one runs from the next frame.
    /// </summary>
    public void ChangeState(BirdState newState)
    {
        CurrentState = newState;
    }

    #endregion
}
