// A world object that completes an objective when the player uses it (hold E): the gate winch, later the
// capacitor, the HELIOS plans and the broadcast console. Usable once, and only while its objective is the
// current one, so it cannot be used too early. Used fires for its visuals (LeverHandle) and sounds.
using System;
using Axiom.Core;
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.World
{
    public class ObjectiveInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private ObjectiveData objective;
        [Tooltip("Text key of the verb on the HUD prompt, e.g. prompt.winch = RELEASE WINCH.")]
        [SerializeField] private string promptKey = "prompt.winch";
        [Tooltip("The point the player must be near and able to see (defaults to this object).")]
        [SerializeField] private Transform focusPoint;
        [Tooltip("Optional. Hidden once used (a note that is picked up).")]
        [SerializeField] private GameObject hideWhenUsed;

        public event Action Used;

        public Vector3 Position => (focusPoint != null ? focusPoint : transform).position;
        public string PromptKey => promptKey;
        public bool CanInteract => !used && objectives.IsCurrent(objective);

        private bool used;

        private void OnEnable() => Interactables.Register(this);

        private void OnDisable() => Interactables.Unregister(this);

        public void Interact(GameObject interactor)
        {
            if (!CanInteract) return;
            used = true;
            if (hideWhenUsed != null) hideWhenUsed.SetActive(false);
            Used?.Invoke();
            objectives.Complete(objective);
        }
    }
}
