// Builds gameplay props for setup step 14 (positions are zone-local = world positions).
//   Lever: a lever on a steel post (the Courtyard gate winch, the archive's Laboratory bolt release), under a
//          gold lamp with a LightZone, so the player is lit (and easier to spot) while using it.
//   Door : a barrier in a doorway, opened by a ZoneGate when its objective is done. A carving NavMeshObstacle
//          keeps guards from planning a path through it before. The Library gate and the Laboratory door sink
//          into the ground (loud); the archive door slides into the wall (quiet).
//   Pocket: invisible walls behind the last open door until the next zone is built.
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
        public readonly struct DoorSpec
        {
            public readonly Vector3 Size;
            public readonly string Surface;
            public readonly Vector3 OpenOffset;
            public readonly float Seconds;
            public readonly float NoiseRadius;
            public readonly bool Loud; // gate creak + clang, otherwise a latch click

            public DoorSpec(Vector3 size, string surface, Vector3 openOffset, float seconds, float noiseRadius, bool loud)
            {
                Size = size;
                Surface = surface;
                OpenOffset = openOffset;
                Seconds = seconds;
                NoiseRadius = noiseRadius;
                Loud = loud;
            }
        }

        // yaw 180 = the handle faces south (-Z).
        public static GameObject BuildLever(Transform parent, string name, Vector3 position, float yaw,
            ObjectiveManager manager, ObjectiveData objective, string promptKey, Color lampColour)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            KitPlacer.Box(root.transform, "Post", new Vector3(0f, 0.55f, 0f), new Vector3(0.6f, 1.1f, 0.35f), "Concordat");
            KitPlacer.Box(root.transform, "Drum", new Vector3(0f, 1.25f, 0f), new Vector3(0.9f, 0.3f, 0.3f), "Wood");

            // Handle pivot on the front of the post (local +Z).
            var pivot = new GameObject("HandlePivot").transform;
            pivot.SetParent(root.transform, false);
            pivot.SetLocalPositionAndRotation(new Vector3(0f, 0.9f, 0.22f), Quaternion.Euler(-35f, 0f, 0f));
            KitPlacer.Prop(pivot, "Handle", new Vector3(0f, 0.3f, 0f), new Vector3(0.07f, 0.6f, 0.07f), "Concordat");
            KitPlacer.Prop(pivot, "Grip", new Vector3(0f, 0.6f, 0f), new Vector3(0.22f, 0.08f, 0.08f), "Wood");

            var lever = root.AddComponent<ObjectiveInteractable>();
            EditorAssetUtils.Wire(lever, ("objectives", manager), ("objective", objective), ("focusPoint", pivot));
            SetString(lever, "promptKey", promptKey);

            AudioSource source = AudioSetupTool.Configure3D(root.AddComponent<AudioSource>(), SfxGroup());
            var handle = root.AddComponent<LeverHandle>();
            EditorAssetUtils.Wire(handle, ("lever", lever), ("handle", pivot), ("audioSource", source), ("sound", LatchSound()));
            var so = new SerializedObject(handle);
            so.FindProperty("pulledEuler").vector3Value = new Vector3(40f, 0f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();

            // Gold light = the way forward (GDD light language); the LightZone makes the player lit here.
            var lamp = new GameObject("LeverLamp").AddComponent<Light>();
            lamp.transform.SetParent(root.transform, false);
            lamp.transform.localPosition = new Vector3(0f, 2.6f, 0.6f);
            lamp.type = LightType.Point;
            lamp.color = lampColour;
            lamp.intensity = 10f;
            lamp.range = 6f;
            lamp.shadows = LightShadows.None;
            var zone = new GameObject("LeverLightZone") { layer = LayerMask.NameToLayer("Ignore Raycast") };
            zone.transform.SetParent(root.transform, false);
            zone.transform.localPosition = new Vector3(0f, 1.5f, 1.2f);
            var box = zone.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(3f, 3f, 3f);
            EditorAssetUtils.Wire(zone.AddComponent<LightZone>(), ("box", box));
            return root;
        }

        // `position` is the bottom centre of the doorway. The barrier is centred in the wall, so its edges
        // hide in the stone. VisionBlocker: guards cannot see through it; the NavMesh bake (Environment only)
        // ignores it, so the obstacle decides.
        // yaw 90 for a door in a wall that runs along Z.
        public static GameObject BuildDoor(Transform parent, string name, Vector3 position, DoorSpec spec,
            ObjectiveManager manager, ObjectiveData opensAfter, NoiseEventChannel noise, float yaw = 0f)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = position;
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

            GameObject panel = KitPlacer.Prop(root.transform, "Barrier", new Vector3(0f, spec.Size.y * 0.5f, 0f), spec.Size, spec.Surface);
            panel.layer = LayerMask.NameToLayer("VisionBlocker");
            panel.AddComponent<BoxCollider>().size = spec.Size;
            var obstacle = panel.AddComponent<NavMeshObstacle>();
            obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.size = new Vector3(spec.Size.x, spec.Size.y, 0.6f);
            obstacle.carving = true;

            AudioSource source = AudioSetupTool.Configure3D(root.AddComponent<AudioSource>(), SfxGroup());
            var gate = root.AddComponent<ZoneGate>();
            SoundSet opening = spec.Loud
                ? SoundLibraryBuilder.Set("SS_GateOpening", "World/creak", 1f, 0.7f, 0.8f, 3f, 40f)
                : LatchSound();
            SoundSet opened = spec.Loud
                ? SoundLibraryBuilder.Set("SS_GateOpened", "World/impactMetal_heavy", 1f, 0.8f, 0.9f, 3f, 40f)
                : null;
            EditorAssetUtils.Wire(gate, ("objectives", manager), ("opensAfter", opensAfter), ("panel", panel.transform),
                ("obstacle", obstacle), ("noiseChannel", noise), ("audioSource", source),
                ("openingSound", opening), ("openedSound", opened));
            var so = new SerializedObject(gate);
            so.FindProperty("openOffset").vector3Value = spec.OpenOffset;
            so.FindProperty("seconds").floatValue = spec.Seconds;
            so.FindProperty("noiseRadius").floatValue = spec.NoiseRadius;
            so.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        // Three invisible walls around a doorway's far side (centre = the middle of the pocket).
        public static void BuildPocket(Transform parent, string name, Vector3 centre, Vector2 size)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            float halfX = size.x * 0.5f, halfZ = size.y * 0.5f;
            Wall(root, "Back", centre + new Vector3(0f, 2f, halfZ), new Vector3(size.x, 4f, 0.3f));
            Wall(root, "West", centre + new Vector3(-halfX, 2f, 0f), new Vector3(0.3f, 4f, size.y));
            Wall(root, "East", centre + new Vector3(halfX, 2f, 0f), new Vector3(0.3f, 4f, size.y));
        }

        private static void Wall(Transform parent, string name, Vector3 position, Vector3 size)
        {
            var go = new GameObject(name) { layer = LayerMask.NameToLayer("Ignore Raycast") };
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.AddComponent<BoxCollider>().size = size;
        }

        internal static SoundSet LatchSound() => SoundLibraryBuilder.Set("SS_Lever", "World/metalLatch", 0.9f, 0.95f, 1.05f, 1.5f, 15f);

        internal static AudioMixerGroup SfxGroup() => AudioMixerBuilder.Group(AudioMixerBuilder.LoadOrCreateMixer(), "SFX");

        public static void SetString(Object target, string field, string value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).stringValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
