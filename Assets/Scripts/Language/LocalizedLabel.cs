using TMPro;
using UnityEngine;

/// <summary>
/// Writes a label in the language of the player when the scene starts.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class LocalizedLabel : MonoBehaviour
{
    #region Inspector

    [Tooltip("Text of the label in each language.")]
    [SerializeField] private LocalizedText content;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        GetComponent<TMP_Text>().text = content.Current;
    }

    #endregion
}
