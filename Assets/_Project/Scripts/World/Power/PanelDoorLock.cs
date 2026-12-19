// PANEL DOOR LOCK — the capacitor hall's door has an electromagnetic lock fed by the wing's power. Only during a
// blackout (LabPowerGrid.IsBlackout) can the player pull it open (OPEN PANEL DOOR, hold E); that completes its
// objective, and the door's ZoneGate slides the panel aside. Once open it stays open, even when the power returns.
// ROADMAP 2.x: the Volta trap fixed to the panel will open it too.
using Axiom.Core;
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.World
{
    public class PanelDoorLock : MonoBehaviour, IInteractable
    {
        [SerializeField] private LabPowerGrid grid;
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private ObjectiveData objective;
        [SerializeField] private string prompt = "OPEN PANEL DOOR";
        [SerializeField] private Transform focusPoint;

        public Vector3 Position => (focusPoint != null ? focusPoint : transform).position;
        public string Prompt => prompt;
        public bool CanInteract => !used && grid.IsBlackout && objectives.IsCurrent(objective);

        private bool used;

        private void OnEnable() => Interactables.Register(this);

        private void OnDisable() => Interactables.Unregister(this);

        public void Interact(GameObject interactor)
        {
            if (!CanInteract) return;
            used = true;
            objectives.Complete(objective);
        }
    }
}
