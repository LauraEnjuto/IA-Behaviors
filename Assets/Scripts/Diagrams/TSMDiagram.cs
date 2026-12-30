using UnityEngine;

/// <summary>
/// Shows the TSM brain: one switch with its cases and the wait timer.
/// </summary>
public class TSMDiagram : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Brain to show.")]
    [SerializeField] private PatrolTSM brain;

    [Tooltip("One box per state, in the order of the State enum.")]
    [SerializeField] private DiagramBox[] stateBoxes;

    [Tooltip("Bar that fills up while the bird waits.")]
    [SerializeField] private RectTransform timerFill;

    #endregion

    #region Unity Lifecycle

    private void LateUpdate()
    {
        for (int i = 0; i < stateBoxes.Length; i++)
            stateBoxes[i].Show(i == (int)brain.CurrentState ? DiagramBox.Look.Active : DiagramBox.Look.Idle);

        timerFill.localScale = new Vector3(brain.WaitProgress, 1f, 1f);
    }

    #endregion
}
