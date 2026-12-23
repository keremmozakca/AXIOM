// Shuts a ZoneGate again once the player is through it (Courtyard -> Library). Without this, guards who chased AXIOM across the
// Courtyard followed him in, and up to five of them hunted him in the room where he has to look for things. Now reaching the
// Library shakes them off: they lose him at the gate and search the Courtyard. A guard at his heels still gets in.
// It waits until the objective is done, the player is well inside (so he can never be locked out) and the doorway is free.
// The way back to the Courtyard is the Service Walk, as the story wants it. After a checkpoint reload it is shut at once.
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.World
{
    [RequireComponent(typeof(ZoneGate))]
    public class GateShutsBehindPlayer : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectives;
        [Tooltip("The objective that means: he is through.")]
        [SerializeField] private ObjectiveData closesAfter;
        [SerializeField] private ZoneGate gate;
        [SerializeField] private Transform player;
        [Tooltip("How far (m) behind the gate, on its local +Z side, the player must be.")]
        [SerializeField, Min(1f)] private float insideDistance = 3f;
        [Tooltip("Nobody may stand in this box round the doorway (half size, local).")]
        [SerializeField] private Vector3 doorway = new Vector3(1.6f, 1f, 0.9f);
        [Tooltip("Player, NPCs and people lying on the floor.")]
        [SerializeField] private LayerMask bodies;

        // Subscribed in Awake: the component only runs between the objective and the closing.
        private void Awake()
        {
            objectives.ObjectiveCompleted += OnObjectiveCompleted;
            enabled = false;
        }

        private void OnDestroy() => objectives.ObjectiveCompleted -= OnObjectiveCompleted;

        private void OnObjectiveCompleted(ObjectiveData objective, bool instant)
        {
            if (objective != closesAfter) return;
            if (instant) gate.Close(true);
            else enabled = true;
        }

        private void Update()
        {
            if (transform.InverseTransformPoint(player.position).z < insideDistance) return;
            if (Physics.CheckBox(transform.position + Vector3.up * 1.1f, doorway, transform.rotation, bodies, QueryTriggerInteraction.Ignore)) return;
            gate.Close(false);
            enabled = false;
        }
    }
}
