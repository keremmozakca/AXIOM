// PANEL DOOR LOCK — the capacitor hall's door has an electromagnetic lock fed by the wing's power. Only during a
// blackout (LabPowerGrid.IsBlackout) can the player pull it open (OPEN PANEL DOOR, hold E); that completes its
// objective, and the door's ZoneGate slides the panel aside. Once open it stays open, even when the power returns.
// The other way in (GDD): a Volta trap fixed to the panel (IVoltaSocket) overloads the lock without a blackout;
// if the "cut the power" objective is still open, the Volta shortcut completes it too.
using Axiom.Core;
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.World
{
    public class PanelDoorLock : MonoBehaviour, IInteractable, IVoltaSocket
    {
        [SerializeField] private LabPowerGrid grid;
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private ObjectiveData objective;
        [SerializeField] private string promptKey = "prompt.open_panel";
        [SerializeField] private Transform focusPoint;
        [Tooltip("Optional. Completed first when a Volta trap opens the door before the power was cut.")]
        [SerializeField] private ObjectiveData skippedByVolta;
        [Tooltip("Optional. The trap shown fixed to the keypad after a Volta shortcut.")]
        [SerializeField] private GameObject voltaVisual;

        public Vector3 Position => (focusPoint != null ? focusPoint : transform).position;
        public string PromptKey => promptKey;
        public bool CanInteract => !used && grid.IsBlackout && objectives.IsCurrent(objective);
        public bool CanAcceptVolta => !used && (objectives.IsCurrent(objective) || objectives.IsCurrent(skippedByVolta));

        private bool used;

        private void Awake()
        {
            if (voltaVisual != null) voltaVisual.SetActive(false);
        }

        private void OnEnable()
        {
            Interactables.Register(this);
            VoltaSockets.Register(this);
        }

        private void OnDisable()
        {
            Interactables.Unregister(this);
            VoltaSockets.Unregister(this);
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract) return;
            used = true;
            objectives.Complete(objective);
        }

        public void AcceptVolta()
        {
            if (!CanAcceptVolta) return;
            used = true;
            if (voltaVisual != null) voltaVisual.SetActive(true);
            if (objectives.IsCurrent(skippedByVolta)) objectives.Complete(skippedByVolta);
            objectives.Complete(objective);
        }
    }
}
