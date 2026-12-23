// Edit-mode tool for the guard AI slice. Menu: AXIOM/Setup/4. Place Guards (all zones).
//   1. Creates the shared assets: GuardProfile, NoiseSettings, the Noise and GuardAlert event channels.
//   2. Adds the stealth components to the Player (health, footstep noise, StealthTarget) and wires them.
//   3. Builds the route markers of every guard in GuardCast (stops, wait times, look points) with their PatrolRoute.
//   4. Rebuilds the guard prefabs and places one guard instance under "NPCs" per entry (a zone that is not built is skipped)
//      (each instance's suspicion indicator is pointed at the Main Camera).
// Then it saves Academy.unity. Safe to run again: existing objects are reused and re-wired.
using Axiom.AI;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class GuardSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string ProfilePath = "Assets/_Project/Data/Guards/GuardProfile_Concordat.asset";
        private const string NoiseSettingsPath = "Assets/_Project/Data/Player/NoiseSettings.asset";
        private const string NoiseChannelPath = "Assets/_Project/Data/Events/NoiseChannel.asset";
        private const string AlertChannelPath = "Assets/_Project/Data/Events/GuardAlertChannel.asset";
        internal const string LookAtName = "LookAt";

        // Names other setup tools ask for (the table itself is GuardCast).
        public const string ArchivistName = GuardCast.ArchivistName;
        public const string LabWestName = GuardCast.LabWestName;
        public const string LabEastName = GuardCast.LabEastName;
        public const string MeetingOfficerName = GuardCast.MeetingOfficerName;

        [MenuItem("AXIOM/Setup/4. Place Guards (all zones)")]
        public static void Run()
        {
            if (!UiKit.EnsureTmpEssentials()) return; // the suspicion indicator uses TextMeshPro
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }

            var profile = EditorAssetUtils.LoadOrCreate<GuardProfile>(ProfilePath);
            var noiseSettings = EditorAssetUtils.LoadOrCreate<NoiseSettings>(NoiseSettingsPath);
            var noiseChannel = EditorAssetUtils.LoadOrCreate<NoiseEventChannel>(NoiseChannelPath);
            var alertChannel = EditorAssetUtils.LoadOrCreate<GuardAlertChannel>(AlertChannelPath);

            StealthTarget target = SetUpPlayer(noiseSettings, noiseChannel);
            if (target == null) return;

            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;
            var prefabs = new System.Collections.Generic.Dictionary<GuardPrefabBuilder.Look, GameObject>();
            foreach (GuardPrefabBuilder.Look look in System.Enum.GetValues(typeof(GuardPrefabBuilder.Look)))
                prefabs[look] = GuardPrefabBuilder.Build(look, profile, noiseChannel, alertChannel);
            Transform npcs = EditorAssetUtils.FindOrCreateRoot("NPCs").transform;

            foreach (GuardCast.Spec spec in GuardCast.All)
            {
                Transform markers = level.Find($"{spec.Zone}/Markers");
                if (markers == null)
                {
                    Debug.LogWarning($"[AXIOM] {spec.Zone} not found, {spec.Name} skipped. Run 'AXIOM/Setup/3. Build Academy Level'.");
                    continue;
                }
                PlaceGuard(spec.Name, prefabs[spec.Look], npcs, BuildRoute(markers, spec), target);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Guards placed in every zone.");
        }

        // Called by batch mode: Unity.exe -batchmode -executeMethod Axiom.EditorTools.GuardSetupTool.RunFromCommandLine
        public static void RunFromCommandLine()
        {
            EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            Run();
        }

        private static StealthTarget SetUpPlayer(NoiseSettings noiseSettings, NoiseEventChannel noiseChannel)
        {
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            if (!player.TryGetComponent(out PlayerMotor motor) || !player.TryGetComponent(out PlayerStance stance))
            {
                Debug.LogError("[AXIOM] Player is missing. Run 'AXIOM/Setup/2. Build Player and Camera' first.");
                return null;
            }

            var health = EditorAssetUtils.GetOrAdd<PlayerHealth>(player);
            var emitter = EditorAssetUtils.GetOrAdd<PlayerNoiseEmitter>(player);
            var target = EditorAssetUtils.GetOrAdd<StealthTarget>(player);

            EditorAssetUtils.Wire(emitter, ("settings", noiseSettings), ("noiseChannel", noiseChannel),
                ("motor", motor), ("stance", stance));
            EditorAssetUtils.Wire(target, ("controller", player.GetComponent<CharacterController>()),
                ("stance", stance), ("motor", motor), ("health", health));
            return target;
        }

        // One marker per stop (yellow), and under it the point he looks at (blue). Existing markers are moved, extra ones removed.
        private static PatrolRoute BuildRoute(Transform markers, GuardCast.Spec spec)
        {
            Transform group = GreyboxKit.Group(markers, spec.RouteName);
            var waits = new float[spec.Stops.Length];
            for (int i = 0; i < spec.Stops.Length; i++)
            {
                GuardCast.Stop stop = spec.Stops[i];
                waits[i] = stop.WaitSeconds;
                Transform marker = GreyboxKit.Marker(group, $"Waypoint_{i}", stop.Position, 0f, GreyboxKit.MarkerColor.Yellow);
                Transform look = marker.Find(LookAtName);
                if (stop.LookAt.HasValue)
                    GreyboxKit.Marker(marker, LookAtName, stop.LookAt.Value - stop.Position, 0f, GreyboxKit.MarkerColor.Blue);
                else if (look != null) Object.DestroyImmediate(look.gameObject);
            }
            for (int i = group.childCount - 1; i >= spec.Stops.Length; i--) Object.DestroyImmediate(group.GetChild(i).gameObject);
            return SetUpRoute(group, waits);
        }

        internal static PatrolRoute SetUpRoute(Transform routeTransform, float[] waitSeconds)
        {
            var route = EditorAssetUtils.GetOrAdd<PatrolRoute>(routeTransform.gameObject);
            var so = new SerializedObject(route);
            SerializedProperty waypoints = so.FindProperty("waypoints");
            waypoints.arraySize = routeTransform.childCount;
            for (int i = 0; i < routeTransform.childCount; i++)
            {
                SerializedProperty element = waypoints.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("point").objectReferenceValue = routeTransform.GetChild(i);
                element.FindPropertyRelative("waitSeconds").floatValue = i < waitSeconds.Length ? waitSeconds[i] : 0f;
                element.FindPropertyRelative("lookAt").objectReferenceValue = routeTransform.GetChild(i).Find(LookAtName);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return route;
        }

        private static void PlaceGuard(string name, GameObject prefab, Transform parent, PatrolRoute route, StealthTarget target)
        {
            Transform existing = parent.Find(name);
            // A guard who changed clothes comes from another prefab: replace him (the later setup steps wire him again).
            if (existing != null && PrefabUtility.GetCorrespondingObjectFromSource(existing.gameObject) != prefab)
            {
                Object.DestroyImmediate(existing.gameObject);
                existing = null;
            }
            GameObject guard = existing != null
                ? existing.gameObject
                : (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            guard.name = name;

            // Start on the first stop, looking where he will look there (or towards the second stop).
            Vector3 start = route.GetPosition(0);
            if (!route.TryGetFacing(0, start, out float yaw) && route.Count > 1)
            {
                Vector3 toNext = route.GetPosition(1) - start;
                yaw = Mathf.Atan2(toNext.x, toNext.z) * Mathf.Rad2Deg;
            }
            guard.transform.SetPositionAndRotation(start, Quaternion.Euler(0f, yaw, 0f));

            EditorAssetUtils.Wire(guard.GetComponent<GuardBrain>(), ("target", target), ("patrolRoute", route));
            EditorAssetUtils.Wire(guard.GetComponent<VisionSensor>(), ("target", target));
            EditorAssetUtils.Wire(guard.GetComponentInChildren<Axiom.UI.SuspicionIndicator>(),
                ("cameraTransform", EditorAssetUtils.FindOrCreateRoot("Main Camera").transform));
        }
    }
}
