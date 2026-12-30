using UnityEngine;

/// <summary>
/// Plays a short sound when the bird changes what it is doing.
/// Every bird has its own voice for when it sees the player.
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

    [Tooltip("Played when the bird sees the player.")]
    [SerializeField] private AudioClip lookSound;

    [Header("Volume")]
    [Tooltip("Volume of the patrol and wait sounds, which repeat all the time.")]
    [SerializeField, Range(0f, 1f)] private float routineVolume = 0.25f;

    [Tooltip("Volume of the sound for seeing the player.")]
    [SerializeField, Range(0f, 1f)] private float lookVolume = 0.8f;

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
        switch (action)
        {
            case BirdAction.Patrol:
                audioSource.PlayOneShot(patrolSound, routineVolume);
                break;
            case BirdAction.Wait:
                audioSource.PlayOneShot(waitSound, routineVolume);
                break;
            case BirdAction.Look:
                audioSource.PlayOneShot(lookSound, lookVolume);
                break;
        }
    }

    #endregion
}
