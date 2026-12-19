// Builds the Courtyard's gameplay objects for setup step 14 (positions are world positions = Courtyard local).
//   Winch : a lever on a steel post in the north-east corner of the east arcade, facing the yard, under a gold
//           lamp with a LightZone, so the player is lit (and easier to spot) while using it.
//   Gate  : the Concordat barrier in the Library arch. ZoneGate sinks it 5.6 m into the ground when the winch
//           objective is done; a carving NavMeshObstacle keeps guards from planning a path through it before.
//   Pocket: invisible walls behind the gate until the Library is built (ROADMAP 1.4 removes them).
using Axiom.Audio;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

namespace Axiom.EditorTools
{
    public static class WorldPropsBuilder
    {
        public static void BuildWinch(Transform parent, ObjectiveManager manager, ObjectiveData objective, Color lampColour)
        {
            var root = new GameObject("GateWinch");
            root.transform.SetParent(parent, false);
            root.transform.SetLocalPositionAndRotation(new Vector3(18.9f, 0f, 55.35f), Quaternion.Euler(0f, 180f, 0f));
            KitPlacer.Box(root.transform, "Post", new Vector3(0f, 0.55f, 0f), new Vector3(0.6f, 1.1f, 0.35f), "Concordat");
            KitPlacer.Box(root.transform, "Drum", new Vector3(0f, 1.25f, 0f), new Vector3(0.9f, 0.3f, 0.3f), "Wood");

            // Handle pivot on the yard side of the post (local +Z faces the yard after the 180° turn).
            var pivot = new GameObject("HandlePivot").transform;
            pivot.SetParent(root.transform, false);
            pivot.SetLocalPositionAndRotation(new Vector3(0f, 0.9f, 0.22f), Quaternion.Euler(-35f, 0f, 0f));
            KitPlacer.Prop(pivot, "Handle", new Vector3(0f, 0.3f, 0f), new Vector3(0.07f, 0.6f, 0.07f), "Concordat");
            KitPlacer.Prop(pivot, "Grip", new Vector3(0f, 0.6f, 0f), new Vector3(0.22f, 0.08f, 0.08f), "Wood");

            var lever = root.AddComponent<ObjectiveInteractable>();
            EditorAssetUtils.Wire(lever, ("objectives", manager), ("objective", objective), ("focusPoint", pivot));
            SetString(lever, "prompt", "RELEASE WINCH");

            AudioSource source = AudioSetupTool.Configure3D(root.AddComponent<AudioSource>(), SfxGroup());
            var handle = root.AddComponent<LeverHandle>();
            EditorAssetUtils.Wire(handle, ("lever", lever), ("handle", pivot), ("audioSource", source),
                ("sound", SoundLibraryBuilder.Set("SS_Lever", "World/metalLatch", 0.9f, 0.95f, 1.05f, 1.5f, 15f)));
            var so = new SerializedObject(handle);
            so.FindProperty("pulledEuler").vector3Value = new Vector3(40f, 0f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();

            // Gold light = the way forward (GDD light language); the LightZone makes the player lit here.
            var lamp = new GameObject("WinchLamp").AddComponent<Light>();
            lamp.transform.SetParent(root.transform, false);
            lamp.transform.localPosition = new Vector3(0f, 2.6f, 0.6f);
            lamp.type = LightType.Point;
            lamp.color = lampColour;
            lamp.intensity = 10f;
            lamp.range = 6f;
            lamp.shadows = LightShadows.None;
            var zone = new GameObject("WinchLightZone") { layer = LayerMask.NameToLayer("Ignore Raycast") };
            zone.transform.SetParent(root.transform, false);
            zone.transform.localPosition = new Vector3(0f, 1.5f, 1.2f);
            var box = zone.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(3f, 3f, 3f);
            EditorAssetUtils.Wire(zone.AddComponent<LightZone>(), ("box", box));
        }

        public static void BuildGate(Transform parent, ObjectiveManager manager, ObjectiveData opensAfter, NoiseEventChannel noise)
        {
            var root = new GameObject("LibraryGate");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0f, 0f, 56.25f);

            // The barrier sits inside the arch; its edges hide in the stone. VisionBlocker: guards cannot see
            // through it, and the NavMesh bake (Environment only) ignores it, so the obstacle decides.
            GameObject panel = KitPlacer.Prop(root.transform, "Barrier", new Vector3(0f, 2.7f, 0f), new Vector3(3.2f, 5.4f, 0.3f), "Concordat");
            panel.layer = LayerMask.NameToLayer("VisionBlocker");
            panel.AddComponent<BoxCollider>().size = new Vector3(3.2f, 5.4f, 0.3f);
            var obstacle = panel.AddComponent<NavMeshObstacle>();
            obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.size = new Vector3(3.2f, 5.4f, 0.6f);
            obstacle.carving = true;

            AudioSource source = AudioSetupTool.Configure3D(root.AddComponent<AudioSource>(), SfxGroup());
            var gate = root.AddComponent<ZoneGate>();
            EditorAssetUtils.Wire(gate, ("objectives", manager), ("opensAfter", opensAfter), ("panel", panel.transform),
                ("obstacle", obstacle), ("noiseChannel", noise), ("audioSource", source),
                ("openingSound", SoundLibraryBuilder.Set("SS_GateOpening", "World/creak", 1f, 0.7f, 0.8f, 3f, 40f)),
                ("openedSound", SoundLibraryBuilder.Set("SS_GateOpened", "World/impactMetal_heavy", 1f, 0.8f, 0.9f, 3f, 40f)));
            var so = new SerializedObject(gate);
            so.FindProperty("openOffset").vector3Value = new Vector3(0f, -5.6f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void BuildTempPocket(Transform parent)
        {
            var root = new GameObject("TempBlocker_LibraryNotBuilt").transform;
            root.SetParent(parent, false);
            Wall(root, "Back", new Vector3(0f, 2f, 60f), new Vector3(5f, 4f, 0.3f));
            Wall(root, "West", new Vector3(-2.4f, 2f, 58.25f), new Vector3(0.3f, 4f, 3.5f));
            Wall(root, "East", new Vector3(2.4f, 2f, 58.25f), new Vector3(0.3f, 4f, 3.5f));
        }

        private static void Wall(Transform parent, string name, Vector3 position, Vector3 size)
        {
            var go = new GameObject(name) { layer = LayerMask.NameToLayer("Ignore Raycast") };
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.AddComponent<BoxCollider>().size = size;
        }

        private static AudioMixerGroup SfxGroup() => AudioMixerBuilder.Group(AudioMixerBuilder.LoadOrCreateMixer(), "SFX");

        private static void SetString(Object target, string field, string value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).stringValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
