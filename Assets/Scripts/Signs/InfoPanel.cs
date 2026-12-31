using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Card on the screen that shows the explanation of one sign at a time.
/// Closes when the player walks somewhere else.
/// </summary>
public class InfoPanel : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Root of the card, hidden while no sign is open.")]
    [SerializeField] private GameObject card;

    [Tooltip("Stripe that takes the color of the sign.")]
    [SerializeField] private Image colorStripe;

    [Tooltip("Title of the card.")]
    [SerializeField] private TMP_Text titleText;

    [Tooltip("Explanation of the card.")]
    [SerializeField] private TMP_Text explanationText;

    [Tooltip("The card closes when this player starts walking.")]
    [SerializeField] private Movement player;

    [Tooltip("Plays the sounds of the card.")]
    [SerializeField] private AudioSource audioSource;

    [Header("Sounds")]
    [Tooltip("Played when the card opens.")]
    [SerializeField] private AudioClip openSound;

    [Tooltip("Played when the card closes.")]
    [SerializeField] private AudioClip closeSound;

    #endregion

    #region Properties

    public InfoSign OpenSign { get; private set; }

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        card.SetActive(false);
    }

    private void OnEnable()
    {
        player.OnDestinationChosen += Close;
    }

    private void OnDisable()
    {
        player.OnDestinationChosen -= Close;
    }

    #endregion

    #region Public API

    /// <summary>
    /// Shows the explanation of a sign, replacing the one that was open.
    /// </summary>
    public void Open(InfoSign sign)
    {
        OpenSign = sign;
        titleText.text = sign.Title;
        explanationText.text = sign.Explanation;
        colorStripe.color = sign.Color;
        card.SetActive(true);
        audioSource.PlayOneShot(openSound);
    }

    /// <summary>
    /// Hides the card if it is open.
    /// </summary>
    public void Close()
    {
        if (OpenSign == null) return;

        OpenSign = null;
        card.SetActive(false);
        audioSource.PlayOneShot(closeSound);
    }

    #endregion
}
