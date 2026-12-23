// KEY CARRIER — this guard carries a key (the Library archive key, GDD zone 3). The key can only be taken
// from the guard's body once he is knocked out (takedown), and only while taking it is the current objective.
// Then the HUD shows "HOLD [E]  TAKE ARCHIVE KEY" over the body, like any other IInteractable; taking it hides
// the key on his belt and completes the objective (which lets the archive door be unlocked).
// Later (ROADMAP 3.6) the Mesmer Lens can make him open the door himself instead.
using Axiom.Core;
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardKeyCarrier : MonoBehaviour, IInteractable
    {
        [SerializeField] private GuardBrain brain;
        [SerializeField] private ObjectiveManager objectives;
        [Tooltip("Completed when the key is taken.")]
        [SerializeField] private ObjectiveData objective;
        [SerializeField] private string promptKey = "prompt.take_key";
        [Tooltip("The key model on the belt; hidden once taken.")]
        [SerializeField] private GameObject keyVisual;
        [Tooltip("Where the prompt focuses, above the guard's root (the body lies on the floor).")]
        [SerializeField] private float focusHeight = 0.4f;

        public Vector3 Position => transform.position + Vector3.up * focusHeight;
        public string PromptKey => promptKey;
        public bool CanInteract => !taken && brain.IsUnconscious && objectives.IsCurrent(objective);

        private bool taken;

        private void OnEnable() => Interactables.Register(this);

        private void OnDisable() => Interactables.Unregister(this);

        public void Interact(GameObject interactor)
        {
            if (!CanInteract) return;
            taken = true;
            if (keyVisual != null) keyVisual.SetActive(false);
            objectives.Complete(objective);
        }
    }
}
