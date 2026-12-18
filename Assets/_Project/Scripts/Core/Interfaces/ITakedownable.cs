// Anything the player can knock out from behind (guards now; maybe civilians later).
// Every enabled target adds itself to TakedownTargets.All, so the player's takedown script can look through
// the short list of candidates each frame without any Find or GetComponent calls.
using System.Collections.Generic;
using UnityEngine;

namespace Axiom.Core
{
    public interface ITakedownable
    {
        Vector3 Position { get; }
        bool CanBeTakenDownFrom(Vector3 attackerPosition);
        void TakeDown(Vector3 attackerPosition);
    }

    public static class TakedownTargets
    {
        private static readonly List<ITakedownable> all = new List<ITakedownable>();
        public static IReadOnlyList<ITakedownable> All => all;

        public static void Register(ITakedownable target) => all.Add(target);

        public static void Unregister(ITakedownable target) => all.Remove(target);
    }
}
