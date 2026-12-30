using UnityEngine;

/// <summary>
/// Shows the State Driven brain: one box per state class,
/// and arrows that light up when a state hands over to another.
/// </summary>
public class StateDrivenDiagram : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Brain to show.")]
    [SerializeField] private PatrolStateDriven brain;

    [Tooltip("Boxes of the states: Patrol, Wait and Looking.")]
    [SerializeField] private DiagramBox[] stateBoxes;

    [Tooltip("Arrows between the states.")]
    [SerializeField] private DiagramArrow[] arrows;

    #endregion

    #region Private Fields

    private int shownIndex;

    #endregion

    #region Unity Lifecycle

    private void LateUpdate()
    {
        int currentIndex = GetStateIndex(brain.CurrentState);
        if (currentIndex != shownIndex)
        {
            foreach (DiagramArrow arrow in arrows) arrow.LightIfTaken(shownIndex, currentIndex);
            shownIndex = currentIndex;
        }

        for (int i = 0; i < stateBoxes.Length; i++)
            stateBoxes[i].Show(i == currentIndex ? DiagramBox.Look.Active : DiagramBox.Look.Idle);
    }

    #endregion

    #region Private Methods

    private static int GetStateIndex(BirdState state)
    {
        if (state is Patrol) return 0;
        return state is Wait ? 1 : 2;
    }

    #endregion
}
