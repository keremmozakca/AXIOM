// Play-mode developer shortcut. Menu: AXIOM/Debug/Teleport/...
// Moves the player to a fixed spot facing a fixed way (and turns the camera with them), for testing a part of
// the level without walking there. Editor-only; never part of a build. Only works while in Play mode.
using Axiom.Player;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class DebugTeleportMenu
    {
        private const string Root = "AXIOM/Debug/Teleport/";

        [MenuItem(Root + "Amphitheatre Door (inside)")]
        private static void AmphiDoor() => Teleport(new Vector3(0f, 0.05f, 17.8f), 0f);

        [MenuItem(Root + "Courtyard Gate Winch")]
        private static void GateWinch() => Teleport(new Vector3(18.9f, 0.05f, 53.7f), 0f);

        [MenuItem(Root + "Library Gate")]
        private static void LibraryGate() => Teleport(new Vector3(0f, 0.05f, 53.5f), 0f);

        [MenuItem(Root + "Amphitheatre Door (inside)", true)]
        [MenuItem(Root + "Courtyard Gate Winch", true)]
        [MenuItem(Root + "Library Gate", true)]
        private static bool InPlayMode() => EditorApplication.isPlaying;

        private static void Teleport(Vector3 position, float yaw)
        {
            var player = Object.FindFirstObjectByType<CharacterController>();
            if (player == null) return;
            player.enabled = false; // a CharacterController keeps its own copy of the position
            player.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            player.enabled = true;
            var look = Object.FindFirstObjectByType<PlayerCameraLook>();
            if (look != null) look.ResetView(yaw);
            Debug.Log($"[AXIOM] Debug teleport to {position}");
        }
    }
}
