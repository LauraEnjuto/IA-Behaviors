using UnityEngine;

/// <summary>
/// Plays a soft tap when the bird starts walking or stops to wait.
/// </summary>
[RequireComponent(typeof(BirdBody), typeof(AudioSource))]
public class BirdSounds : MonoBehaviour
{
    #region Inspector

    [Header("Sounds")]
    [Tooltip("Played when the bird goes back to its route.")]
    [SerializeField] private AudioClip patrolSound;

    [Tooltip("Played when the bird stops to wait.")]
    [SerializeField] private AudioClip waitSound;

    [Header("Volume")]
    [Tooltip("Volume of both sounds. Keep it low, they repeat all the time.")]
    [SerializeField, Range(0f, 1f)] private float volume = 0.25f;

    #endregion

    #region Private Fields

    private BirdBody body;
    private AudioSource audioSource;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        body = GetComponent<BirdBody>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        body.OnActionChanged += PlayActionSound;
    }

    private void OnDisable()
    {
        body.OnActionChanged -= PlayActionSound;
    }

    #endregion

    #region Private Methods

    private void PlayActionSound(BirdAction action)
    {
        if (action == BirdAction.Patrol) audioSource.PlayOneShot(patrolSound, volume);
        else if (action == BirdAction.Wait) audioSource.PlayOneShot(waitSound, volume);
    }

    #endregion
}
