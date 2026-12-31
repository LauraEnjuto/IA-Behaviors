using UnityEngine;

/// <summary>
/// Moves the player with the arrow keys or WASD.
/// Up and down walk, left and right turn. Solid objects stop the player.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class Movement : MonoBehaviour
{
    #region Inspector

    [Header("Movement")]
    [Tooltip("Walking speed in meters per second.")]
    [SerializeField, Min(0f)] private float moveSpeed = 3f;

    [Tooltip("Turn speed in degrees per second.")]
    [SerializeField, Min(0f)] private float rotationSpeed = 150f;

    [Tooltip("Area the player can walk in, in meters from the scene center.")]
    [SerializeField] private Vector2 walkAreaHalfSizeMeters = new Vector2(10.5f, 4.6f);

    [Header("References")]
    [Tooltip("Animator of the player model.")]
    [SerializeField] private Animator animator;

    #endregion

    #region Private Fields

    private const string IdleAnimation = "idle";
    private const string WalkAnimation = "walk";
    private const float AnimationBlendSeconds = 0.15f;

    private CharacterController controller;
    private bool isWalking;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float turnInput = Input.GetAxis("Horizontal");
        float walkInput = Input.GetAxis("Vertical");

        transform.Rotate(Vector3.up, turnInput * rotationSpeed * Time.deltaTime);
        Walk(walkInput * moveSpeed * Time.deltaTime);
        UpdateAnimation(!Mathf.Approximately(walkInput, 0f));
    }

    #endregion

    #region Private Methods

    private void Walk(float distanceMeters)
    {
        Vector3 destination = transform.position + transform.forward * distanceMeters;
        destination.x = Mathf.Clamp(destination.x, -walkAreaHalfSizeMeters.x, walkAreaHalfSizeMeters.x);
        destination.y = 0f;
        destination.z = Mathf.Clamp(destination.z, -walkAreaHalfSizeMeters.y, walkAreaHalfSizeMeters.y);
        controller.Move(destination - transform.position);
    }

    private void UpdateAnimation(bool shouldWalk)
    {
        if (isWalking == shouldWalk) return;
        isWalking = shouldWalk;
        animator.CrossFadeInFixedTime(isWalking ? WalkAnimation : IdleAnimation, AnimationBlendSeconds);
    }

    #endregion
}
