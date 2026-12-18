// Connects the lighting to the stealth rules (called by LightingSetupTool after the lamps are placed):
//   - Player: adds PlayerLightExposure and wires it into StealthTarget, so guards can ask "is the player lit?".
//   - LightZones: one box per pool of lamp light (Amphitheatre hall, Courtyard door, Library gate post).
//     Outside them the player is in the dark and guards see only half as far.
//   - Searchlight: adds SearchlightDetector and a send-only AlertBroadcaster (it calls guards, ignores calls).
// Zone boxes are world-space and match the grey-box layout; resize them in the Inspector if the level changes.
using Axiom.AI;
using Axiom.Core.Events;
using Axiom.Player;
using Axiom.World;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class LightGameplayBuilder
    {
        private const string AlertChannelPath = "Assets/_Project/Data/Events/GuardAlertChannel.asset";

        public static void Build(Transform lightingRoot)
        {
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            if (!player.TryGetComponent(out StealthTarget target))
            {
                Debug.LogError("[AXIOM] Player has no StealthTarget. Run '4. Place Guards (Courtyard)' first.");
                return;
            }
            var exposure = EditorAssetUtils.GetOrAdd<PlayerLightExposure>(player);
            EditorAssetUtils.Wire(target, ("lightExposure", exposure));

            BuildZones(EditorAssetUtils.FindOrCreateChild(lightingRoot, "LightZones"));
            BuildSearchlightDetector(lightingRoot, target, exposure);
        }

        private static void BuildZones(Transform group)
        {
            // The whole lecture hall is lamp-lit (prologue: no hiding there).
            Zone(group, "Zone_Amphitheatre", new Vector3(0f, 1.5f, 10f), new Vector3(24f, 9f, 20f));
            // Courtyard: the gold pool at the door you came through, and the lit gate post (gold + red lamps).
            Zone(group, "Zone_CourtyardDoor", new Vector3(0f, 1.5f, 23f), new Vector3(7f, 3f, 5f));
            Zone(group, "Zone_GatePost", new Vector3(0f, 1.5f, 52.75f), new Vector3(16f, 3f, 6.5f));
        }

        private static void Zone(Transform group, string name, Vector3 center, Vector3 size)
        {
            Transform zone = EditorAssetUtils.FindOrCreateChild(group, name);
            zone.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            zone.SetPositionAndRotation(center, Quaternion.identity);
            var box = EditorAssetUtils.GetOrAdd<BoxCollider>(zone.gameObject);
            box.isTrigger = true;
            box.center = Vector3.zero;
            box.size = size;
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<LightZone>(zone.gameObject), ("box", box));
        }

        private static void BuildSearchlightDetector(Transform lightingRoot, StealthTarget target, PlayerLightExposure exposure)
        {
            Transform pivot = lightingRoot.Find("Zone2_Courtyard_Lights/Searchlight");
            Light beam = pivot != null ? pivot.GetComponentInChildren<Light>() : null;
            if (beam == null)
            {
                Debug.LogError("[AXIOM] Searchlight beam not found under Lighting/Zone2_Courtyard_Lights.");
                return;
            }

            var radio = EditorAssetUtils.GetOrAdd<AlertBroadcaster>(pivot.gameObject);
            EditorAssetUtils.Wire(radio, ("alertChannel", AssetDatabase.LoadAssetAtPath<GuardAlertChannel>(AlertChannelPath)));
            var radioSettings = new SerializedObject(radio);
            radioSettings.FindProperty("receivesAlerts").boolValue = false;
            radioSettings.ApplyModifiedPropertiesWithoutUndo();

            var detector = EditorAssetUtils.GetOrAdd<SearchlightDetector>(pivot.gameObject);
            EditorAssetUtils.Wire(detector, ("beam", beam), ("target", target), ("exposure", exposure), ("radio", radio));
            EditorAssetUtils.SetInt(detector, "occlusionMask", LayerMask.GetMask("Environment", "VisionBlocker"));
            // The sweeping beam crosses a standing player in about 1.1 s, so 0.6 s spots anyone who just stands there.
            var detectorSettings = new SerializedObject(detector);
            detectorSettings.FindProperty("spotTime").floatValue = 0.6f;
            detectorSettings.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
