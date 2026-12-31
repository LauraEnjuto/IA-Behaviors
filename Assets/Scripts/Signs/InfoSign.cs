using UnityEngine;

/// <summary>
/// Sign that explains one technique.
/// Opens and closes with a click or a tap.
/// </summary>
public class InfoSign : MonoBehaviour
{
    #region Inspector

    [Header("Content")]
    [Tooltip("Title of the explanation.")]
    [SerializeField] private string title;

    [Tooltip("Short explanation of the technique.")]
    [SerializeField] private LocalizedText explanation;

    [Tooltip("Color of the card stripe.")]
    [SerializeField] private Color color = Color.white;

    [Header("References")]
    [Tooltip("Card that shows the explanation.")]
    [SerializeField] private InfoPanel panel;

    #endregion

    #region Properties

    public string Title => title;
    public string Explanation => explanation.Current;
    public Color Color => color;

    #endregion

    #region Unity Lifecycle

    private void OnMouseDown()
    {
        if (panel.OpenSign == this) panel.Close();
        else panel.Open(this);
    }

    #endregion
}
