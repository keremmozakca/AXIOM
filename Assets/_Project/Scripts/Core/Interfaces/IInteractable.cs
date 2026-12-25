// Anything the player can use with the Interact input (hold E / X): levers, doors, notes, consoles.
// Every enabled interactable adds itself to Interactables.All, so PlayerInteractor can look through the short
// list each frame without any Find, GetComponent or physics query (same pattern as TakedownTargets).
using System.Collections.Generic;
using UnityEngine;

namespace Axiom.Core
{
    public interface IInteractable
    {
        Vector3 Position { get; }       // the point the player must be near and see
        string PromptKey { get; }       // text key of the verb on the HUD, e.g. "prompt.winch" = RELEASE WINCH
        bool CanInteract { get; }       // false when used up or not needed yet
        bool GivesWay => false;         // true = only used when nothing else is in reach (a body on the floor)
        void Interact(GameObject interactor);
    }

    public static class Interactables
    {
        private static readonly List<IInteractable> all = new List<IInteractable>();
        public static IReadOnlyList<IInteractable> All => all;

        public static void Register(IInteractable interactable) => all.Add(interactable);

        public static void Unregister(IInteractable interactable) => all.Remove(interactable);
    }
}
