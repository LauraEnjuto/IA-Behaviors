using UnityEngine;

/// <summary>
/// Widens the view on narrow windows, so the sides of the scene are never cut.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    #region Inspector

    [Tooltip("Aspect ratio the scene was framed for. Narrower windows get a wider view.")]
    [SerializeField, Min(0.1f)] private float designedAspect = 16f / 9f;

    #endregion

    #region Private Fields

    private Camera fittedCamera;
    private float designedFieldOfView;
    private float fittedAspect;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        fittedCamera = GetComponent<Camera>();
        designedFieldOfView = fittedCamera.fieldOfView;
    }

    private void Update()
    {
        if (Mathf.Approximately(fittedAspect, fittedCamera.aspect)) return;
        fittedAspect = fittedCamera.aspect;

        float widening = Mathf.Max(1f, designedAspect / fittedAspect);
        float halfHeight = Mathf.Tan(designedFieldOfView * 0.5f * Mathf.Deg2Rad) * widening;
        fittedCamera.fieldOfView = 2f * Mathf.Atan(halfHeight) * Mathf.Rad2Deg;
    }

    #endregion
}
