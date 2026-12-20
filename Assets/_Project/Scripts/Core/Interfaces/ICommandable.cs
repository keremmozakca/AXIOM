// Something the Mesmer Lens can give one order to (GDD: eye contact, one command, once per NPC).
// The lens finds candidates through the static Commandables list (each receiver registers itself while enabled),
// so nothing is searched for in the scene at runtime.
//   IsEligible    : awake, sees the player, has not raised the alarm, never commanded before.
//   WasCommanded  : already obeyed once; the lens shows a grey, crossed-out ring and cannot use it.
//   PreferredOrder: the order this NPC is good for right now (the archivist with the key: OpenDoor).
using System.Collections.Generic;
using UnityEngine;

namespace Axiom.Core
{
    public enum MesmerOrder { SearchThere, OpenDoor, ForgetAndSleep }

    public interface ICommandable
    {
        Transform Body { get; }
        Vector3 EyePosition { get; }
        bool IsEligible { get; }
        bool WasCommanded { get; }
        MesmerOrder PreferredOrder { get; }

        // point: where to search (SearchThere). seconds: how long to sleep (ForgetAndSleep).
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
