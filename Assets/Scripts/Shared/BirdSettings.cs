using UnityEngine;

/// <summary>
/// Values shared by the three birds, so only their decision making is different.
/// </summary>
[CreateAssetMenu(fileName = "BirdSettings", menuName = "IA Behaviors/Bird Settings")]
public class BirdSettings : ScriptableObject
{
    #region Inspector

    [Header("Movement")]
    [Tooltip("Patrol speed in meters per second.")]
    [SerializeField, Min(0f)] private float patrolSpeed = 2f;

    [Tooltip("Turn speed in degrees per second.")]
    [SerializeField, Min(0f)] private float turnSpeedDegrees = 480f;

    [Header("Decisions")]
    [Tooltip("The bird stops and looks at the player inside this distance, in meters.")]
    [SerializeField, Min(0f)] private float lookDistanceMeters = 3.8f;

    [Tooltip("The bird keeps looking until the player is this far, in meters. Larger than the look distance to avoid flicker.")]
    [SerializeField, Min(0f)] private float forgetDistanceMeters = 4.4f;

    [Tooltip("Time the bird waits at each waypoint, in seconds.")]
    [SerializeField, Min(0f)] private float waitSeconds = 1f;

    #endregion

    #region Properties

    public float PatrolSpeed => patrolSpeed;
    public float TurnSpeedDegrees => turnSpeedDegrees;
    public float LookDistanceMeters => lookDistanceMeters;
    public float ForgetDistanceMeters => forgetDistanceMeters;
    public float WaitSeconds => waitSeconds;

    #endregion
}
