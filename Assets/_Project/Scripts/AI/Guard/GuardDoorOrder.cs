// DOOR ORDER — the Mesmer "Open the door" order for the guard who carries a key (GDD zone 3: the archivist has the
// archive key; the Library's first Mesmer is "Kapıyı aç"). Usable while taking the key is the current objective.
// Execute runs when the commanded guard reaches StandPoint: it completes the key objective and then the unlock
// objective, which opens the archive door exactly as if the player had taken the key and used it.
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardDoorOrder : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectives;
        [Tooltip("The 'take the key' objective (must be current for the order to be possible).")]
        [SerializeField] private ObjectiveData keyObjective;
        [Tooltip("The 'unlock the door' objective that opens the door.")]
        [SerializeField] private ObjectiveData unlockObjective;
        [Tooltip("Where the guard stands to work the lock (in front of the door, on the hall side).")]
        [SerializeField] private Transform standPoint;

        public bool IsAvailable => objectives.IsCurrent(keyObjective);
        public Vector3 StandPoint => standPoint.position;

        public void Execute()
        {
            if (!IsAvailable) return;
            objectives.Complete(keyObjective);
            objectives.Complete(unlockObjective);
        }
    }
}
