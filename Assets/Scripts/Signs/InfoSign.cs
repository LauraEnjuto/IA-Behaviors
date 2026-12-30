using UnityEngine;

/// <summary>
/// Sign that explains one technique.
/// Opens with E when the player is close, or with a click from anywhere.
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

    [Header("Interaction")]
    [Tooltip("The player can read the sign inside this distance, in meters.")]
    [SerializeField, Min(0f)] private float interactDistanceMeters = 2f;

    [Header("References")]
    [Tooltip("Character that reads the sign.")]
    [SerializeField] private Transform player;

    [Tooltip("Card that shows the explanation.")]
    [SerializeField] private InfoPanel panel;

    [Tooltip("Key hint shown while the player is close.")]
    [SerializeField] private GameObject keyHint;

    #endregion

    #region Private Fields

    private const KeyCode InteractKey = KeyCode.E;

    private bool isPlayerNear;

    #endregion

    #region Properties

    public string Title => title;
    public string Explanation => explanation.Current;
    public Color Color => color;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        keyHint.SetActive(false);
    }

    private void Update()
    {
        bool wasPlayerNear = isPlayerNear;
        isPlayerNear = Vector3.Distance(transform.position, player.position) <= interactDistanceMeters;

        if (isPlayerNear != wasPlayerNear) keyHint.SetActive(isPlayerNear);
        if (isPlayerNear && Input.GetKeyDown(InteractKey)) ToggleCard();
        if (wasPlayerNear && !isPlayerNear && panel.OpenSign == this) panel.Close();
    }

    private void OnMouseDown()
    {
        ToggleCard();
    }

    #endregion

    #region Private Methods

    private void ToggleCard()
    {
        if (panel.OpenSign == this) panel.Close();
        else panel.Open(this);
    }

    #endregion
}
