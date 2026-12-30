using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Arrow between two states. Lights up for a moment when the brain takes it.
/// </summary>
public class DiagramArrow : MonoBehaviour
{
    #region Inspector

    [Header("Transition")]
    [Tooltip("Index of the box where the arrow starts.")]
    [SerializeField, Min(0)] private int fromIndex;

    [Tooltip("Index of the box where the arrow ends.")]
    [SerializeField, Min(0)] private int toIndex;

    [Header("Look")]
    [Tooltip("Pieces of the arrow: line and head.")]
    [SerializeField] private Image[] pieces;

    [Tooltip("Color while the arrow is not used.")]
    [SerializeField] private Color idleColor = Color.gray;

    [Tooltip("Color when the arrow is taken.")]
    [SerializeField] private Color activeColor = Color.green;

    [Tooltip("Time the arrow stays lit, in seconds.")]
    [SerializeField, Min(0.01f)] private float litSeconds = 0.8f;

    #endregion

    #region Private Fields

    private float remainingLitSeconds;

    #endregion

    #region Unity Lifecycle

    private void Update()
    {
        remainingLitSeconds = Mathf.Max(0f, remainingLitSeconds - Time.deltaTime);
        Color color = Color.Lerp(idleColor, activeColor, remainingLitSeconds / litSeconds);
        foreach (Image piece in pieces) piece.color = color;
    }

    #endregion

    #region Public API

    /// <summary>
    /// Lights the arrow if it joins these two states.
    /// </summary>
    public void LightIfTaken(int previousIndex, int newIndex)
    {
        if (previousIndex == fromIndex && newIndex == toIndex) remainingLitSeconds = litSeconds;
    }

    #endregion
}
