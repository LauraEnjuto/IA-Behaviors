using BehaviorTrees;
using UnityEngine;

/// <summary>
/// Brain 3: a Behavior Tree. It asks the same question every frame:
/// is there a player to look at? If not, it patrols.
/// </summary>
[RequireComponent(typeof(BirdBody))]
public class BirdBT : BehaviorTree
{
    protected override Node SetupTree()
    {
        BirdBody body = GetComponent<BirdBody>();

        return new Selector(
            new Sequence(
                new CheckEnemyInRange(body),
                new TaskLook(body)),
            new SequenceLeftRight(
                new TaskPatrol(body),
                new TaskWait(body)));
    }
}
