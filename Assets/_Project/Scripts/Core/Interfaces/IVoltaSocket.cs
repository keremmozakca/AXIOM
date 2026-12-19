// Something a Volta trap can be fixed to instead of the floor: GDD "fixed to a locked door panel, it opens the
// door". Every enabled socket adds itself to VoltaSockets.All, so the VoltaPlacer can look through the short
// list without any Find or physics query (same pattern as Interactables).
using System.Collections.Generic;
using UnityEngine;

namespace Axiom.Core
{
    public interface IVoltaSocket
    {
        Vector3 Position { get; }       // where the trap is fixed (the keypad)
        bool CanAcceptVolta { get; }    // false when already open or not needed yet
        void AcceptVolta();
    }

    public static class VoltaSockets
    {
        private static readonly List<IVoltaSocket> all = new List<IVoltaSocket>();
        public static IReadOnlyList<IVoltaSocket> All => all;

        public static void Register(IVoltaSocket socket) => all.Add(socket);

        public static void Unregister(IVoltaSocket socket) => all.Remove(socket);
    }
}
