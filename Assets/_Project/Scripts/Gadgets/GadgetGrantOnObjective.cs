// Gives the player charges of a gadget when an objective is completed (GDD: the Mesmer Lens is found in Lenz's book
// in the prologue). It also runs when a checkpoint reload replays the objectives already done (instant = true),
// so a player who continues from the Library still has the lens (with the charges the difficulty allows after a restart).
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.Gadgets
{
    public class GadgetGrantOnObjective : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private ObjectiveData objective;
        [SerializeField] private GadgetBelt belt;
        [SerializeField] private GadgetData gadget;
        [SerializeField, Min(1)] private int charges = 3;

        private void OnEnable() => objectives.ObjectiveCompleted += OnObjectiveCompleted;

        private void OnDisable() => objectives.ObjectiveCompleted -= OnObjectiveCompleted;

        private void OnObjectiveCompleted(ObjectiveData done, bool instant)
        {
            if (done == objective) belt.AddCharges(gadget, instant ? belt.CheckpointCharges(charges) : charges);
        }
    }
}
