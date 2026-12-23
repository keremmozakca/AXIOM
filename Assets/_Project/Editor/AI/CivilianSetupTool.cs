// Edit-mode tool for the civilian AI. Menu: AXIOM/Setup/17. Place Civilians (Amphitheatre + Library).
//   1. Creates the shared CivilianProfile (Data/Civilians) and one prefab per look (CivilianCast: students, girls,
//      Clara, the janitor, Professors Vale, Hale and Marsh), dressed by CostumeLooks and FacultyLooks.
//   2. Writes each zone's civilian markers (activity routes with wait times, safe points) under its Markers
//      group (blue: what he looks at there), so the level tool keeps them when it rebuilds the geometry.
//   3. Places one civilian per entry of CivilianCast.All under NPCs/Civilians. Each instance gets the player, its route, its
//      zone's safe points and guards, its pose and the camera. No guard in the Amphitheatre, so its students flee; the
//      others report to the guards of their zone.
//   4. Checks every civilian route on the NavMesh and saves Academy.unity. Safe to run again.
using System.Collections.Generic;
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.EditorTools
{
    public static class CivilianSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string ProfilePath = "Assets/_Project/Data/Civilians/CivilianProfile_Student.asset";
        private const string ClassmatePath = "Assets/_Project/Data/Civilians/CivilianProfile_Classmate.asset";
        private const string NoiseChannelPath = "Assets/_Project/Data/Events/NoiseChannel.asset";
        private const string AlertChannelPath = "Assets/_Project/Data/Events/GuardAlertChannel.asset";

        [MenuItem("AXIOM/Setup/17. Place Civilians (Amphitheatre + Library)")]
        public static void Run()
        {
            if (!UiKit.EnsureTmpEssentials()) return;
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            if (!EditorAssetUtils.FindOrCreateRoot("Player").TryGetComponent(out StealthTarget target))
            {
                Debug.LogError("[AXIOM] Player has no StealthTarget. Run '4. Place Guards' first.");
                return;
            }

            CivilianProfile profile = LoadOrCreateProfile();
            CivilianProfile classmate = ClassmateProfile(profile);
            var noise = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>(NoiseChannelPath);
            var alert = AssetDatabase.LoadAssetAtPath<GuardAlertChannel>(AlertChannelPath);
            CivilianProfile professor = CivilianRecognitionSetup.ProfessorProfile(profile), janitor = CivilianRecognitionSetup.JanitorProfile(profile);
            var prefabs = new Dictionary<CivilianCast.Look, GameObject>();
            foreach (CivilianCast.Look look in System.Enum.GetValues(typeof(CivilianCast.Look)))
            {
                var (body, dress, role) = CivilianCast.Wardrobe(look);
                prefabs[look] = CivilianPrefabBuilder.Build($"Civilian_{look}", body, dress,
                    role == CivilianRole.Professor ? professor : role == CivilianRole.Janitor ? janitor : profile, noise, alert);
            }

            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;
            Transform npcs = EditorAssetUtils.FindOrCreateRoot("NPCs").transform;
            Transform group = GreyboxKit.Group(npcs, "Civilians");
            Transform cameraTransform = EditorAssetUtils.FindOrCreateRoot("Main Camera").transform;

            foreach (CivilianCast.Spec spec in CivilianCast.All)
            {
                Transform markers = level.Find($"{spec.Zone}/Markers");
                if (markers == null) continue;
                Transform civMarkers = GreyboxKit.Group(markers, "Civilians");
                PatrolRoute route = BuildRoute(civMarkers, spec);
                Transform[] safe = BuildSafePoints(civMarkers, spec.Zone);
                GuardBrain[] guards = FindGuards(npcs, spec.Zone);
                Place(spec, prefabs[spec.Look], group, route, safe, guards, target, cameraTransform);
            }

            CivilianRecognitionSetup.Wire(group, classmate);
            CheckRoutes(level);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] {CivilianCast.All.Length} civilians placed in the Amphitheatre, the Library and the main block.");
        }

        // GDD numbers; a civilian's suspicion fills faster than a guard's (they are jumpy), so "full" = scared.
        // A copy of the student profile with no suspicion fill: found playing at the very start, the Amphitheatre
        // students fled from Lucian standing at his own desk right after the prologue.
        private static CivilianProfile ClassmateProfile(CivilianProfile student)
        {
            var classmate = EditorAssetUtils.LoadOrCreate<CivilianProfile>(ClassmatePath);
            EditorUtility.CopySerialized(student, classmate);
            classmate.name = "CivilianProfile_Classmate";
            classmate.suspicionFillRate = 0f;
            EditorUtility.SetDirty(classmate);
            AssetDatabase.SaveAssets();
            return classmate;
        }

        private static CivilianProfile LoadOrCreateProfile()
        {
            bool isNew = AssetDatabase.LoadAssetAtPath<CivilianProfile>(ProfilePath) == null;
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Data/Civilians")) AssetDatabase.CreateFolder("Assets/_Project/Data", "Civilians");
            var profile = EditorAssetUtils.LoadOrCreate<CivilianProfile>(ProfilePath);
            if (isNew)
            {
                profile.visionAngle = 120f;
                profile.visionRange = 12f;
                profile.suspicionFillRate = 1.6f;
                profile.suspicionDrainRate = 0.3f;
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
            }
            return profile;
        }

        private static PatrolRoute BuildRoute(Transform civMarkers, CivilianCast.Spec spec)
        {
            Transform routeGroup = GreyboxKit.Group(civMarkers, $"Route_{spec.Name}");
            for (int i = 0; i < spec.Points.Length; i++)
            {
                Transform point = GreyboxKit.Marker(routeGroup, $"Point_{i}", spec.Points[i], 0f, GreyboxKit.MarkerColor.Teal);
                GreyboxKit.Marker(point, GuardSetupTool.LookAtName, spec.LookAts[i] - spec.Points[i], 0f, GreyboxKit.MarkerColor.Blue);
            }
            for (int i = routeGroup.childCount - 1; i >= spec.Points.Length; i--) Object.DestroyImmediate(routeGroup.GetChild(i).gameObject);
            return GuardSetupTool.SetUpRoute(routeGroup, spec.Waits);
        }

        private static Transform[] BuildSafePoints(Transform civMarkers, string zone)
        {
            Transform safeGroup = GreyboxKit.Group(civMarkers, "SafePoints");
            Vector3[] points = CivilianCast.SafePoints[zone];
            var result = new Transform[points.Length];
            for (int i = 0; i < points.Length; i++)
                result[i] = GreyboxKit.Marker(safeGroup, $"Safe_{i}", points[i], 0f, GreyboxKit.MarkerColor.Green);
            return result;
        }

        private static GuardBrain[] FindGuards(Transform npcs, string zone)
        {
            var guards = new List<GuardBrain>();
            foreach (string name in CivilianCast.ZoneGuards[zone])
            {
                Transform guard = npcs.Find(name);
                if (guard != null) guards.Add(guard.GetComponent<GuardBrain>());
            }
            return guards.ToArray();
        }

        private static void Place(CivilianCast.Spec spec, GameObject prefab, Transform parent, PatrolRoute route, Transform[] safe,
            GuardBrain[] guards, StealthTarget target, Transform cameraTransform)
        {
            Transform existing = parent.Find(spec.Name);
            if (existing != null) Object.DestroyImmediate(existing.gameObject); // the prefab may have changed
            var civilian = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            civilian.name = spec.Name;
            Vector3 start = route.GetPosition(0);
            Vector3 toWork = spec.LookAts[0] - start;
            toWork.y = 0f;
            civilian.transform.SetPositionAndRotation(start, Quaternion.LookRotation(toWork));

            var brain = civilian.GetComponent<CivilianBrain>();
            EditorAssetUtils.Wire(brain, ("target", target), ("route", route));
            EditorAssetUtils.WireArray(brain, "safePoints", safe);
            EditorAssetUtils.WireArray(brain, "guards", guards);
            EditorAssetUtils.Wire(civilian.GetComponent<VisionSensor>(), ("target", target));
            if (civilian.TryGetComponent(out NpcPose pose)) EditorAssetUtils.SetInt(pose, "pose", (int)spec.Pose);
            EditorAssetUtils.Wire(civilian.GetComponentInChildren<CivilianAlertMark>(), ("cameraTransform", cameraTransform));
        }

        private static void CheckRoutes(Transform level)
        {
            var path = new NavMeshPath();
            foreach (CivilianCast.Spec spec in CivilianCast.All)
            for (int i = 0; i < spec.Points.Length; i++)
            {
                Vector3 a = spec.Points[i], b = spec.Points[(i + 1) % spec.Points.Length];
                bool onMesh = NavMesh.SamplePosition(a, out NavMeshHit ha, 1f, NavMesh.AllAreas) &
                              NavMesh.SamplePosition(b, out NavMeshHit hb, 1f, NavMesh.AllAreas);
                if (onMesh) NavMesh.CalculatePath(ha.position, hb.position, NavMesh.AllAreas, path);
                string result = onMesh ? path.status.ToString() : "point not on NavMesh";
                if (result == "PathComplete") Debug.Log($"[AXIOM] NavMesh {spec.Name} {i}: PathComplete");
                else Debug.LogError($"[AXIOM] NavMesh {spec.Name} {i}: {result}");
            }
        }
    }
}
