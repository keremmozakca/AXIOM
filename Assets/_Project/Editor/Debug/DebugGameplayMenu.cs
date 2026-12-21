// Play-mode developer shortcuts. Menu: AXIOM/Debug/...
//   Complete Current Objective : skips ahead in the objective list (gates open as if it was done for real).
//   Knock Out Archivist        : takes the key-carrying guard down as if the player did it from behind, to test
//                                the key, door and objective chain without sneaking up on him.
//   Teleport To Archivist      : puts the player 1.2 m behind the key-carrying guard (or his body).
//   Stun Nearest Guard         : stuns the guard closest to the player for 5 s, as if he stepped on a Volta trap.
//   Drop Volta Under Nearest Guard : places a free trap from the pool at the nearest guard's feet; it arms and
//                                fires through its own trigger (tests the arc, sparks and camera shake).
//   Damage Player (20)         : hurts the player as a guard's bullet would (tests the hurt shake and sound).
//   Teleport In Front Of Archivist : 5 m in front of him, facing him (tests the Mesmer Lens's eye contact).
//   Log Ambient Sound          : every ambient loop with its volume and whether it plays, and any guard speaking.
//   Select Next Gadget         : switches the gadget in hand (until the gadget keys of ROADMAP 2.4 exist).
//   Log All NPC States         : ticks "Log Transitions" on every guard and civilian, so each state change is
//                                written to the Console (for the demo).
// Editor-only; never part of a build. Only works while in Play mode.
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Core.Objectives;
using Axiom.Gadgets;
using Axiom.Player;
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

        // Face to face with the archivist, 5 m in front of him: for testing the Mesmer Lens's eye contact.
        [MenuItem("AXIOM/Debug/Teleport In Front Of Archivist")]
        private static void TeleportInFrontOfArchivist()
        {
            var carrier = Object.FindFirstObjectByType<GuardKeyCarrier>();
            if (carrier == null) return;
            Transform guard = carrier.transform;
            DebugTeleportMenu.Teleport(guard.position + guard.forward * 5f + Vector3.up * 0.05f, guard.eulerAngles.y + 180f);
        }

        [MenuItem("AXIOM/Debug/Log Ambient Sound")]
        private static void LogAmbientSound()
        {
            var player = Object.FindFirstObjectByType<CharacterController>();
            var lines = new System.Text.StringBuilder($"[AXIOM] Ambient sound (player at {player.transform.position}):");
            foreach (AudioSource source in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            {
                if (source.clip == null) continue;
                if (source.loop && source.clip.name.StartsWith("AMB_"))
                    lines.Append($"\n  {source.name}: {(source.isPlaying ? "playing" : "silent")} volume {source.volume:0.00}");
                else if (source.isPlaying && source.clip.name.StartsWith("VO_")) // a guard speaking right now
                    lines.Append($"\n  {source.transform.parent.name} says {source.clip.name}");
            }
            Debug.Log(lines.ToString());
        }

        [MenuItem("AXIOM/Debug/Log All NPC States")]
        private static void LogAllNpcStates()
        {
            int count = 0;
            foreach (MonoBehaviour npc in Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None)) count += SetLog(npc);
            foreach (MonoBehaviour npc in Object.FindObjectsByType<CivilianBrain>(FindObjectsSortMode.None)) count += SetLog(npc);
            Debug.Log($"[AXIOM] Debug: state logs on for {count} NPCs");
        }

        private static int SetLog(MonoBehaviour npc)
        {
            var so = new SerializedObject(npc);
            so.FindProperty("logTransitions").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            return 1;
        }

        [MenuItem("AXIOM/Debug/Stun Nearest Guard")]
        private static void StunNearestGuard()
        {
            GuardStunReceiver nearest = NearestGuard();
            if (nearest != null && nearest.TryStun(5f)) Debug.Log($"[AXIOM] Debug: stunned {nearest.name}");
        }

        [MenuItem("AXIOM/Debug/Drop Volta Under Nearest Guard")]
        private static void DropVolta()
        {
            GuardStunReceiver nearest = NearestGuard();
            if (nearest == null) return;
            foreach (VoltaTrap trap in Object.FindObjectsByType<VoltaTrap>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!trap.IsAvailable) continue;
                trap.Place(nearest.transform.position, Quaternion.identity);
                Debug.Log($"[AXIOM] Debug: Volta trap dropped under {nearest.name}");
                return;
            }
        }

        [MenuItem("AXIOM/Debug/Damage Player (20)")]
        private static void DamagePlayer()
        {
            var health = Object.FindFirstObjectByType<PlayerHealth>();
            health.TakeDamage(20f, health.transform.position + health.transform.forward * 5f);
        }

        private static GuardStunReceiver NearestGuard()
        {
            var player = Object.FindFirstObjectByType<CharacterController>();
            GuardStunReceiver nearest = null;
            float best = float.MaxValue;
            foreach (GuardStunReceiver guard in Object.FindObjectsByType<GuardStunReceiver>(FindObjectsSortMode.None))
            {
                float distance = Vector3.Distance(guard.transform.position, player.transform.position);
                if (distance >= best) continue;
                best = distance;
                nearest = guard;
            }
            return nearest;
        }

        [MenuItem("AXIOM/Debug/Select Next Gadget")]
        private static void SelectNextGadget()
        {
            var belt = Object.FindFirstObjectByType<GadgetBelt>();
            if (belt == null) return;
            belt.SelectNext();
            Debug.Log($"[AXIOM] Debug: gadget in hand = {belt.Selected.displayName}");
        }

        [MenuItem("AXIOM/Debug/Stun Nearest Guard", true)]
        [MenuItem("AXIOM/Debug/Drop Volta Under Nearest Guard", true)]
        [MenuItem("AXIOM/Debug/Damage Player (20)", true)]
        [MenuItem("AXIOM/Debug/Select Next Gadget", true)]
        [MenuItem("AXIOM/Debug/Log All NPC States", true)]
        [MenuItem("AXIOM/Debug/Teleport To Archivist", true)]
        [MenuItem("AXIOM/Debug/Log Ambient Sound", true)]
        [MenuItem("AXIOM/Debug/Teleport In Front Of Archivist", true)]
        [MenuItem("AXIOM/Debug/Complete Current Objective", true)]
        [MenuItem("AXIOM/Debug/Knock Out Archivist", true)]
        private static bool InPlayMode() => EditorApplication.isPlaying;
    }
}
