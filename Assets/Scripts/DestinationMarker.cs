using UnityEngine;

/// <summary>
/// Ring on the ground that shows where the player is going.
/// Pops when it appears and beats softly until the player arrives.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class DestinationMarker : MonoBehaviour
{
    #region Inspector

    [Header("Shape")]
    [Tooltip("Radius of the ring in meters.")]
    [SerializeField, Min(0.05f)] private float radiusMeters = 0.4f;

    [Tooltip("Height over the ground in meters, so the ring is not hidden by it.")]
    [SerializeField, Min(0f)] private float heightMeters = 0.08f;

    [Header("Animation")]
    [Tooltip("How long the ring takes to shrink to its size when it appears.")]
    [SerializeField, Min(0.01f)] private float popSeconds = 0.25f;

    [Tooltip("Size of the ring when it appears, compared to its final size.")]
    [SerializeField, Min(1f)] private float popScale = 2f;

    [Tooltip("How much the ring grows and shrinks while it waits.")]
    [SerializeField, Range(0f, 0.5f)] private float beatAmount = 0.1f;

    [Tooltip("Beats per second.")]
    [SerializeField, Min(0f)] private float beatsPerSecond = 1.5f;

    #endregion

    #region Private Fields

    private const int RingPoints = 40;

    private float shownSeconds;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        LineRenderer ring = GetComponent<LineRenderer>();
        ring.positionCount = RingPoints;
        for (int i = 0; i < RingPoints; i++)
        {
            float angle = i * 2f * Mathf.PI / RingPoints;
            ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radiusMeters);
        }
        Hide();
    }

    private void Update()
    {
        shownSeconds += Time.deltaTime;
        float pop = Mathf.SmoothStep(popScale, 1f, shownSeconds / popSeconds);
        float beat = 1f + beatAmount * Mathf.Sin(shownSeconds * beatsPerSecond * 2f * Mathf.PI);
        transform.localScale = Vector3.one * (pop * beat);
    }

    #endregion

    #region Public API

    /// <summary>
    /// Places the ring on a point of the ground.
    /// </summary>
    public void Show(Vector3 point)
    {
        shownSeconds = 0f;
        transform.position = new Vector3(point.x, heightMeters, point.z);
        transform.localScale = Vector3.one * popScale;
        gameObject.SetActive(true);
    }

    /// <summary>
    /// Removes the ring.
    /// </summary>
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    #endregion
}
