// Anything the player can knock out from behind (guards now; maybe civilians later).
// Every enabled target adds itself to TakedownTargets.All, so the player's takedown script can look through
// the short list of candidates each frame without any Find or GetComponent calls.
// A takedown has two moments: Seize (the attacker grabs him: he stops where he is) and TakeDown (the punch lands: he falls).
using System.Collections.Generic;
using UnityEngine;

namespace Axiom.Core
{
    public interface ITakedownable
    {
        Vector3 Position { get; }  // on the floor under his body (under his hips while he lies)
        Vector3 Forward { get; }
        bool IsLying { get; }      // stunned or asleep: can be reached from any side
        float DistanceFrom(Vector3 attackerPosition); // to the nearest part of him: he is long when he lies
        bool CanBeTakenDownFrom(Vector3 attackerPosition);
        void Seize();
        void TakeDown();
    }

    public static class TakedownTargets
    {
        private static readonly List<ITakedownable> all = new List<ITakedownable>();
        public static IReadOnlyList<ITakedownable> All => all;

        public static void Register(ITakedownable target) => all.Add(target);

        public static void Unregister(ITakedownable target) => all.Remove(target);
    }
}
