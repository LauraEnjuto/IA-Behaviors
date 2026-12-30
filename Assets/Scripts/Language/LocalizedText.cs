using System;
using UnityEngine;

/// <summary>
/// A text in Spanish and English.
/// Shows the one that matches the language of the browser or the computer.
/// </summary>
[Serializable]
public struct LocalizedText
{
    [Tooltip("Text for Spanish speakers.")]
    [TextArea(1, 8)] public string spanish;

    [Tooltip("Text for everyone else.")]
    [TextArea(1, 8)] public string english;

    public string Current => Application.systemLanguage == SystemLanguage.Spanish ? spanish : english;
}
