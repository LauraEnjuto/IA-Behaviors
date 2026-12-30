using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Makes the interface bigger on tall screens, so the text can be read on a phone.
/// </summary>
[RequireComponent(typeof(CanvasScaler))]
public class CanvasFit : MonoBehaviour
{
    #region Inspector

    [Tooltip("Width of the interface on wide screens, in canvas units.")]
    [SerializeField, Min(1f)] private float wideScreenWidth = 1280f;

    [Tooltip("Width of the interface on tall screens. Smaller values make the text bigger.")]
    [SerializeField, Min(1f)] private float tallScreenWidth = 520f;

    #endregion

    #region Private Fields

    private CanvasScaler scaler;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        scaler = GetComponent<CanvasScaler>();
    }

    private void Update()
    {
        float width = Screen.width < Screen.height ? tallScreenWidth : wideScreenWidth;
        if (!Mathf.Approximately(scaler.referenceResolution.x, width))
        {
            scaler.referenceResolution = new Vector2(width, scaler.referenceResolution.y);
        }
    }

    #endregion
}
