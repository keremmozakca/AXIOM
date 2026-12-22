// ROOM ENTRY ALERT — somebody walks upright into an occupied room, and everybody in it looks at the door.
// An invisible box just inside the doorway (its blue arrow, +Z, points into the room). When the masked AXIOM comes in through it:
//   guards  : GuardBrain.Notice — they turn to him with a first suspicion of 0.35, so they are in Suspicious at once and
//             Chase follows as soon as they have really recognised him. That leaves a moment to jump back out.
//   civilians: CivilianBrain.Notice — frightened at once (they then cower, run or report as always).
// Coming in crouched is quiet: nobody looks up, and only their normal senses count. That is the stealthy way in.
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Player;
using UnityEngine;

namespace Axiom.AI
{
    [RequireComponent(typeof(BoxCollider))]
    public class RoomEntryAlert : MonoBehaviour
    {
        [SerializeField] private PlayerCostumeSwitch costume;
        [SerializeField] private PlayerStance stance;
        [SerializeField] private GuardBrain[] guards;
        [SerializeField] private CivilianBrain[] civilians;
        [Tooltip("Only people this close to the door (m) notice it: a guard who left the room does not.")]
        [SerializeField, Min(1f)] private float radius = 14f;
        [Tooltip("The guards' suspicion starts here (0.3 = Suspicious, 1 = Chase).")]
        [SerializeField, Range(0.3f, 0.95f)] private float startSuspicion = 0.35f;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") || !costume.IsMasked || stance.IsCrouching) return;
            Vector3 player = other.transform.position;
            if (Vector3.Dot(player - transform.position, transform.forward) > 0f) return; // on his way out

            foreach (GuardBrain guard in guards)
                if (IsNear(guard.transform)) guard.Notice(player, startSuspicion);
            foreach (CivilianBrain civilian in civilians)
                if (IsNear(civilian.transform)) civilian.Notice(player);
        }

        private bool IsNear(Transform person) => (person.position - transform.position).sqrMagnitude <= radius * radius;

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.4f, 0.7f, 1f);
            Gizmos.DrawRay(transform.position, transform.forward * 1.5f);
        }
    }
}
