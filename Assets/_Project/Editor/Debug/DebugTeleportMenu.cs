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

        [MenuItem(Root + "Dormitory (wardrobe)")]
        private static void Dormitory() => Teleport(new Vector3(8f, 0.05f, -3.5f), 270f);

        [MenuItem(Root + "East Corridor (meeting room)")]
        private static void EastCorridor() => Teleport(new Vector3(14.5f, 0.05f, 0f), 180f);

        [MenuItem(Root + "Grand Corridor (west door)")]
        private static void GrandCorridorWest() => Teleport(MainBlockBuilder.WestDoor + new Vector3(2.5f, 0.05f, 0f), 270f);

        [MenuItem(Root + "Theatre Rim")]
        private static void TheatreRim() => Teleport(new Vector3(-40f, 0.05f, 24f), 220f);

        [MenuItem(Root + "Courtyard West Gate")]
        private static void CourtyardWestGate() => Teleport(CourtyardBuilder.WestGate + new Vector3(2f, 0.05f, 0f), 90f);

        [MenuItem(Root + "Service Walk (lab door)")]
        private static void ServiceWalk() => Teleport(LabBuilder.ServiceDoor + new Vector3(2.5f, 0.05f, 0f), 180f);

        [MenuItem(Root + "Courtyard Gate Winch")]
        private static void GateWinch() => Teleport(new Vector3(18.9f, 0.05f, 53.7f), 0f);

        [MenuItem(Root + "Library Gate")]
        private static void LibraryGate() => Teleport(new Vector3(0f, 0.05f, 53.5f), 0f);

        [MenuItem(Root + "Library Hall (Lenz's desk)")]
        private static void LibraryHall() => Teleport(new Vector3(0f, 0.05f, 69.5f), 0f);

        [MenuItem(Root + "Library West Gallery")]
        private static void WestGallery() => Teleport(new Vector3(-13.5f, 4.05f, 68f), 0f);

        [MenuItem(Root + "Archive Door (hall side)")]
        private static void ArchiveDoor() => Teleport(new Vector3(-9.5f, 0.05f, 83.5f), 0f);

        [MenuItem(Root + "Archive Bolt Release")]
        private static void BoltRelease() => Teleport(new Vector3(14.4f, 0.05f, 94.7f), 0f);

        [MenuItem(Root + "Note: West Gallery Lectern")]
        private static void NoteWest() => Teleport(new Vector3(-14.3f, 4.05f, 73.4f), 0f);

        [MenuItem(Root + "Note: North Gallery Lectern")]
        private static void NoteNorth() => Teleport(new Vector3(8f, 4.05f, 82.6f), 0f);

        [MenuItem(Root + "Lab Entrance")]
        private static void LabEntrance() => Teleport(new Vector3(10f, 0.05f, 99.5f), 0f);

        [MenuItem(Root + "Lab Fuse Box")]
        private static void LabFuseBox() => Teleport(new Vector3(-6.6f, 0.05f, 110f), -90f);

        [MenuItem(Root + "Lab Panel Door")]
        private static void LabPanelDoor() => Teleport(new Vector3(4.8f, 0.05f, 117.9f), 0f);

        [MenuItem(Root + "Capacitor Console")]
        private static void CapacitorConsole() => Teleport(new Vector3(4f, 0.05f, 123.1f), 0f);

        [MenuItem(Root + "Tower Door (outside)")]
        private static void TowerDoor() => Teleport(TowerBuilder.Entrance + new Vector3(0f, 0.05f, -1.8f), 0f); // outside it

        [MenuItem(Root + "Tower Entrance")]
        private static void TowerEntrance() => Teleport(TowerBuilder.W(new Vector3(4f, 0.05f, 136f)), 0f);

        [MenuItem(Root + "Tower Plans Table")]
        private static void TowerPlans() => Teleport(TowerBuilder.W(new Vector3(0.5f, 4.05f, 146.4f)), 0f);

        [MenuItem(Root + "Tower Radio Console")]
        private static void TowerConsole() => Teleport(TowerBuilder.W(new Vector3(4f, 8.05f, 146.5f)), 0f);

        [MenuItem(Root + "Tower Roof (escape)")]
        private static void TowerRoof() => Teleport(TowerBuilder.W(new Vector3(8f, 12.05f, 145f)), 45f);

        [MenuItem(Root + "Amphitheatre Door (inside)", true)]
        [MenuItem(Root + "Dormitory (wardrobe)", true)]
        [MenuItem(Root + "East Corridor (meeting room)", true)]
        [MenuItem(Root + "Grand Corridor (west door)", true)]
        [MenuItem(Root + "Theatre Rim", true)]
        [MenuItem(Root + "Courtyard West Gate", true)]
        [MenuItem(Root + "Service Walk (lab door)", true)]
        [MenuItem(Root + "Tower Entrance", true)]
        [MenuItem(Root + "Tower Plans Table", true)]
        [MenuItem(Root + "Tower Radio Console", true)]
        [MenuItem(Root + "Tower Roof (escape)", true)]
        [MenuItem(Root + "Courtyard Gate Winch", true)]
        [MenuItem(Root + "Library Gate", true)]
        [MenuItem(Root + "Lab Entrance", true)]
        [MenuItem(Root + "Lab Fuse Box", true)]
        [MenuItem(Root + "Lab Panel Door", true)]
        [MenuItem(Root + "Capacitor Console", true)]
        [MenuItem(Root + "Tower Door (outside)", true)]
        [MenuItem(Root + "Library Hall (Lenz's desk)", true)]
        [MenuItem(Root + "Library West Gallery", true)]
        [MenuItem(Root + "Archive Door (hall side)", true)]
        [MenuItem(Root + "Archive Bolt Release", true)]
        [MenuItem(Root + "Note: West Gallery Lectern", true)]
        [MenuItem(Root + "Note: North Gallery Lectern", true)]
        private static bool InPlayMode() => EditorApplication.isPlaying;

        internal static void Teleport(Vector3 position, float yaw)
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
