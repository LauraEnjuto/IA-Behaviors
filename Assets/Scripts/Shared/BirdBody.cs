using System;
using UnityEngine;

/// <summary>
/// What a bird can sense and do. It never decides anything:
/// each brain (TSM, State Driven or Behavior Tree) chooses what to call.
/// </summary>
public class BirdBody : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Values shared by the three birds.")]
    [SerializeField] private BirdSettings settings;

    [Tooltip("Character the bird watches.")]
    [SerializeField] private Transform player;

    [Tooltip("Points of the patrol route, in order.")]
    [SerializeField] private Transform[] waypoints;

    [Tooltip("Animator of the bird model.")]
    [SerializeField] private Animator animator;

    #endregion

    #region Private Fields

    private const string WalkAnimation = "walk";
    private const string WaitAnimation = "look-around";
    private const string LookAnimation = "head-tilt";
    private const float AnimationBlendSeconds = 0.15f;

    private int currentWaypointIndex;
    private bool isWatchingPlayer;

    #endregion

    #region Properties

    public float WaitSeconds => settings.WaitSeconds;
    public BirdAction CurrentAction { get; private set; } = BirdAction.None;

    #endregion

    #region Events

    public event Action<BirdAction> OnActionChanged;

    #endregion

    #region Public API

    /// <summary>
    /// True when the player gets inside the look distance,
    /// and until it goes beyond the forget distance.
    /// </summary>
    public bool CanSeePlayer()
    {
        float maxDistanceMeters = isWatchingPlayer ? settings.ForgetDistanceMeters : settings.LookDistanceMeters;
        isWatchingPlayer = Vector3.Distance(transform.position, player.position) <= maxDistanceMeters;
        return isWatchingPlayer;
    }

    /// <summary>
    /// Walks towards the current waypoint. Returns true on arrival,
    /// when the next waypoint becomes the current one.
    /// </summary>
    public bool MoveToWaypoint()
    {
        StartAction(BirdAction.Patrol, WalkAnimation);

        Vector3 waypointPosition = waypoints[currentWaypointIndex].position;
        TurnTowards(waypointPosition);
        transform.position = Vector3.MoveTowards(transform.position, waypointPosition, settings.PatrolSpeed * Time.deltaTime);
        if (transform.position != waypointPosition) return false;

        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        return true;
    }

    /// <summary>
    /// Stands still and looks around.
    /// </summary>
    public void LookAround()
    {
        StartAction(BirdAction.Wait, WaitAnimation);
    }

    /// <summary>
    /// Stands still and turns to face the player.
    /// </summary>
    public void LookAtPlayer()
    {
        StartAction(BirdAction.Look, LookAnimation);
        TurnTowards(player.position);
    }

    #endregion

    #region Private Methods

    private void TurnTowards(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;
        if (direction == Vector3.zero) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, settings.TurnSpeedDegrees * Time.deltaTime);
    }

    private void StartAction(BirdAction action, string animationName)
    {
        if (CurrentAction == action) return;
        CurrentAction = action;
        animator.CrossFadeInFixedTime(animationName, AnimationBlendSeconds);
        OnActionChanged?.Invoke(action);
    }

    #endregion
}
