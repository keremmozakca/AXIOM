// Play-mode developer shortcuts. Menu: AXIOM/Debug/...
//   Complete Current Objective : skips ahead in the objective list (gates open as if it was done for real).
//   Knock Out Archivist        : takes the key-carrying guard down as if the player did it from behind, to test
//                                the key, door and objective chain without sneaking up on him.
//   Teleport To Archivist      : puts the player 1.2 m behind the key-carrying guard (or his body).
// Editor-only; never part of a build. Only works while in Play mode.
using Axiom.AI.Guard;
using Axiom.Core.Objectives;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class DebugGameplayMenu
    {
        [MenuItem("AXIOM/Debug/Complete Current Objective")]
        private static void CompleteObjective()
        {
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            if (objectives != null && objectives.Current != null) objectives.Complete(objectives.Current);
        }

        [MenuItem("AXIOM/Debug/Knock Out Archivist")]
        private static void KnockOutArchivist()
        {
            var carrier = Object.FindFirstObjectByType<GuardKeyCarrier>();
            if (carrier == null || !carrier.TryGetComponent(out GuardTakedownTarget takedown)) return;
            takedown.TakeDown(carrier.transform.position - carrier.transform.forward);
            Debug.Log("[AXIOM] Debug: archivist knocked out");
        }

        [MenuItem("AXIOM/Debug/Teleport To Archivist")]
        private static void TeleportToArchivist()
        {
            var carrier = Object.FindFirstObjectByType<GuardKeyCarrier>();
            if (carrier == null) return;
            Transform guard = carrier.transform;
            DebugTeleportMenu.Teleport(guard.position - guard.forward * 1.2f + Vector3.up * 0.05f, guard.eulerAngles.y);
        }

        [MenuItem("AXIOM/Debug/Teleport To Archivist", true)]
        [MenuItem("AXIOM/Debug/Complete Current Objective", true)]
        [MenuItem("AXIOM/Debug/Knock Out Archivist", true)]
        private static bool InPlayMode() => EditorApplication.isPlaying;
    }
}
