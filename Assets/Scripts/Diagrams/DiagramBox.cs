using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One box of a brain diagram. Fades between idle, active and failed,
/// so even the quickest decisions can be seen.
/// </summary>
public class DiagramBox : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Background of the box.")]
    [SerializeField] private Image background;

    [Tooltip("Optional line that joins the box with its parent.")]
    [SerializeField] private Image link;

    [Header("Colors")]
    [Tooltip("Color while the brain is not using this box.")]
    [SerializeField] private Color idleColor = Color.white;

    [Tooltip("Color while the brain is using this box.")]
    [SerializeField] private Color activeColor = Color.green;

    [Tooltip("Color when the answer of this box was no.")]
    [SerializeField] private Color failedColor = Color.red;

    #endregion

    #region Private Fields

    private const float FadeSpeed = 9f;
    private const float ActiveScale = 1.07f;

    #endregion

    #region Properties

    public enum Look { Idle, Active, Failed }

    public Look CurrentLook { get; private set; }

    #endregion

    #region Unity Lifecycle

    private void Update()
    {
        float fade = FadeSpeed * Time.deltaTime;
        Color targetColor = GetTargetColor();
        background.color = Color.Lerp(background.color, targetColor, fade);
        if (link != null) link.color = background.color;

        float targetScale = CurrentLook == Look.Active ? ActiveScale : 1f;
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * targetScale, fade);
    }

    #endregion

    #region Public API

    /// <summary>
    /// Changes how the box looks. The change fades in.
    /// </summary>
    public void Show(Look look)
    {
        CurrentLook = look;
    }

    #endregion

    #region Private Methods

    private Color GetTargetColor()
    {
        if (CurrentLook == Look.Active) return activeColor;
        return CurrentLook == Look.Failed ? failedColor : idleColor;
    }

    #endregion
}
