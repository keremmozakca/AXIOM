// FUSE BOX — CUT POWER (hold E) starts the Laboratory blackout (LabPowerGrid). Usable again whenever the
// power is back, so a player who missed the window can try again.
// GDD: "a guard comes to switch it back on". When the power goes, the nearest conscious guard from the
// `responders` list gets the fuse box as a new point of interest (GuardBrain.ReceiveStimulus), so he walks
// over in his Investigate state. The first time it is used, it also completes its objective (cut the power).
// The handle snaps down while the power is out and back up when it returns.
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.World
{
    public class FuseBox : MonoBehaviour, IInteractable
    {
        [SerializeField] private LabPowerGrid grid;
        [SerializeField] private ObjectiveManager objectives;
        [Tooltip("Completed the first time the power is cut (optional).")]
        [SerializeField] private ObjectiveData objective;
        [SerializeField] private string promptKey = "prompt.cut_power";
        [SerializeField] private Transform focusPoint;
        [Tooltip("Guards that may come to restore the power; the nearest conscious one is sent.")]
        [SerializeField] private GuardBrain[] responders;

        [Header("Handle")]
        [SerializeField] private Transform handle;
        [SerializeField] private Vector3 onEuler = new Vector3(-40f, 0f, 0f);
        [SerializeField] private Vector3 offEuler = new Vector3(40f, 0f, 0f);

        public Vector3 Position => (focusPoint != null ? focusPoint : transform).position;
        public string PromptKey => promptKey;
        public bool CanInteract => !grid.IsBlackout;

        private void OnEnable()
        {
            Interactables.Register(this);
            grid.PowerChanged += OnPowerChanged;
        }

        private void OnDisable()
        {
            Interactables.Unregister(this);
            grid.PowerChanged -= OnPowerChanged;
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract) return;
            grid.CutPower();
            SendRepairman();
            if (objective != null && objectives.IsCurrent(objective)) objectives.Complete(objective);
        }

        private void SendRepairman()
        {
            GuardBrain nearest = null;
            float best = float.MaxValue;
            foreach (GuardBrain guard in responders)
            {
                if (guard == null || guard.IsUnconscious) continue;
                float distance = (guard.transform.position - Position).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                nearest = guard;
            }
            if (nearest == null) return;
            nearest.ReceiveStimulus(Position);
            Debug.Log($"[AXIOM] {nearest.name} goes to restore the fuses");
        }

        private void OnPowerChanged(bool powered) =>
            handle.localRotation = Quaternion.Euler(powered ? onEuler : offEuler);
    }
}
