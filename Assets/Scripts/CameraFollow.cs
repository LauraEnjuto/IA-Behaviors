using UnityEngine;

/// <summary>
/// Follows a target, keeping the distance it had when the scene started.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    #region Inspector

    [Tooltip("Object the camera follows.")]
    [SerializeField] private Transform target;

    #endregion

    #region Private Fields

    private Vector3 offsetFromTarget;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        offsetFromTarget = transform.position - target.position;
    }

    private void LateUpdate()
    {
        transform.position = target.position + offsetFromTarget;
    }

    #endregion
}
