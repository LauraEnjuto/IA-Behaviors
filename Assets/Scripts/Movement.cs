using System;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Walks the player to the point of the ground that was clicked or tapped,
/// going around anything in the way.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class Movement : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Animator of the player model.")]
    [SerializeField] private Animator animator;

    [Tooltip("Ring shown on the ground where the player is going.")]
    [SerializeField] private DestinationMarker marker;

    #endregion

    #region Private Fields

    private const string IdleAnimation = "idle";
    private const string WalkAnimation = "walk";
    private const float AnimationBlendSeconds = 0.15f;
    private const float MaxSnapDistanceMeters = 30f;
    private const float ProgressDistanceMeters = 0.15f;
    private const float GiveUpSeconds = 0.5f;

    private NavMeshAgent agent;
    private Camera viewCamera;
    private bool isWalking;
    private Vector3 lastProgressPosition;
    private float secondsWithoutProgress;

    #endregion

    #region Events

    public event Action OnDestinationChosen;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        viewCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && TryGetClickedGround(out Vector3 point)) WalkTo(point);

        if (isWalking && (HasArrived() || IsBlocked())) Stop();
    }

    #endregion

    #region Public API

    /// <summary>
    /// Walks to the closest reachable point and marks it on the ground.
    /// </summary>
    public void WalkTo(Vector3 point)
    {
        if (!NavMesh.SamplePosition(point, out NavMeshHit hit, MaxSnapDistanceMeters, NavMesh.AllAreas)) return;

        lastProgressPosition = transform.position;
        secondsWithoutProgress = 0f;
        agent.SetDestination(hit.position);
        marker.Show(hit.position);
        SetWalking(true);
        OnDestinationChosen?.Invoke();
    }

    #endregion

    #region Private Methods

    private bool TryGetClickedGround(out Vector3 point)
    {
        point = default;
        Ray ray = viewCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.TryGetComponent(out InfoSign _)) return false;
        if (!new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance)) return false;

        point = ray.GetPoint(distance);
        return true;
    }

    private bool HasArrived()
    {
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
    }

    private bool IsBlocked()
    {
        secondsWithoutProgress += Time.deltaTime;
        if (Vector3.Distance(transform.position, lastProgressPosition) > ProgressDistanceMeters)
        {
            lastProgressPosition = transform.position;
            secondsWithoutProgress = 0f;
        }
        return secondsWithoutProgress >= GiveUpSeconds;
    }

    private void Stop()
    {
        agent.ResetPath();
        marker.Hide();
        SetWalking(false);
    }

    private void SetWalking(bool shouldWalk)
    {
        if (isWalking == shouldWalk) return;
        isWalking = shouldWalk;
        animator.CrossFadeInFixedTime(isWalking ? WalkAnimation : IdleAnimation, AnimationBlendSeconds);
    }

    #endregion
}
