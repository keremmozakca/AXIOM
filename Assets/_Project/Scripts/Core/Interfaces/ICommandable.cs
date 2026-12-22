// Something the Mesmer Lens can give one order to (GDD: eye contact, one command, once per NPC).
// The lens finds candidates through the static Commandables list (each receiver registers itself while enabled),
// so nothing is searched for in the scene at runtime.
//   Block         : why he cannot be commanded right now (None = he can). The HUD writes the reason.
//   PreferredOrder: the order this NPC is good for right now (the archivist with the key: OpenDoor; a scared civilian: Forget).
using System.Collections.Generic;
using UnityEngine;

namespace Axiom.Core
{
    public enum MesmerOrder { SearchThere, OpenDoor, ForgetAndSleep, Forget }

    public enum MesmerBlock
    {
        None,             // ready for an order
        AlreadyCommanded, // obeyed once: never again
        Alarmed,          // chases or shoots: too late for eye contact
        NoEyeContact,     // does not look at the player
        Unavailable,      // asleep, stunned, knocked out, or simply not concerned: not worth a word
    }

    public interface ICommandable
    {
        Transform Body { get; }
        Vector3 EyePosition { get; }
        MesmerBlock Block { get; }
        MesmerOrder PreferredOrder { get; }

        // point: where to search (SearchThere). seconds: how long to sleep (ForgetAndSleep) or not to notice the player (Forget).
        bool TryCommand(MesmerOrder order, Vector3 point, float seconds);
    }

    public static class Commandables
    {
        private static readonly List<ICommandable> all = new List<ICommandable>();

        public static IReadOnlyList<ICommandable> All => all;

        public static void Register(ICommandable target)
        {
            if (!all.Contains(target)) all.Add(target);
        }

        public static void Unregister(ICommandable target) => all.Remove(target);
    }
}
