// Edit-mode tool for the civilian AI. Menu: AXIOM/Setup/17. Place Civilians (Amphitheatre + Library).
//   1. Creates the shared CivilianProfile (Data/Civilians) and builds the prefabs: two student colour schemes
//      (navy / burgundy jackets, given out in turn) and the janitor, each dressed by CostumeLooks.
//   2. Writes each zone's civilian markers (activity routes with wait times, safe points) under its Markers
//      group, so the level tool keeps them when it rebuilds the geometry.
//   3. Places one civilian per spec under NPCs/Civilians: six students in the Amphitheatre (their seats and a
//      walk to the stage or the back walkway; no guard there, so they flee), three students and a janitor in
//      the Library (desks, a shelf lane, the east gallery, mopping the hall; they report to the two Library
//      guards). Each instance gets the player, its route, its zone's safe points and guards, and the camera.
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

        private readonly struct Spec
        {
            public readonly string Name, Zone;
            public readonly int Look; // 0 student, 1 janitor, 2 professor
            public readonly Vector3[] Points;
            public readonly float[] Waits;

            public Spec(string name, string zone, int look, Vector3[] points, float[] waits)
            {
                Name = name;
                Zone = zone;
                Look = look;
                Points = points;
                Waits = waits;
            }
        }

        private static readonly string Amphi = AmphitheatreBuilder.RootName, Library = LibraryBuilder.RootName,
            MainBlock = MainBlockBuilder.RootName;

        private static readonly Spec[] Civilians =
        {
            Student("Student_Amphi_0", Amphi, new Vector3(-8f, -2f, 7.2f), new Vector3(-6f, -2.5f, 4f), 10f, 5f),
            Student("Student_Amphi_1", Amphi, new Vector3(4f, -2f, 7.2f), new Vector3(5f, -2.5f, 3.5f), 9f, 6f),
            Student("Student_Amphi_2", Amphi, new Vector3(-3f, -1.5f, 9.2f), new Vector3(-1.5f, -2.5f, 4.5f), 12f, 5f),
            Student("Student_Amphi_3", Amphi, new Vector3(3f, -1f, 11.2f), new Vector3(8f, 0f, 18f), 10f, 6f),
            Student("Student_Amphi_4", Amphi, new Vector3(-7f, -0.5f, 13.2f), new Vector3(-9f, 0f, 18f), 8f, 6f),
            Student("Student_Amphi_5", Amphi, new Vector3(7f, -0.5f, 13.2f), new Vector3(2.5f, 0f, 18.5f), 11f, 5f),
            Student("Student_Library_Desk", Library, new Vector3(-7f, 0f, 63.5f), new Vector3(-7f, 0f, 67.5f), 8f, 5f),
            Student("Student_Library_Shelves", Library, new Vector3(7f, 0f, 73.5f), new Vector3(7f, 0f, 77.5f), 8f, 5f),
            Student("Student_Library_Gallery", Library, new Vector3(13.3f, 4f, 72.7f), new Vector3(13.3f, 4f, 76.8f), 7f, 6f),
            new Spec("Janitor_Library", Library, 1,
                new[] { new Vector3(3f, 0f, 64.5f), new Vector3(3f, 0f, 79f), new Vector3(-3f, 0f, 79f), new Vector3(-3f, 0f, 64.5f) },
                new[] { 3f, 3f, 3f, 3f }),
            // REDESIGN_PLAN §8.3/§9.4: two professors at the meeting table with the officer (long waits = they stand and talk).
            new Spec("Prof_Hale", MainBlock, 2, new[] { new Vector3(22f, 0f, -7f), new Vector3(23f, 0f, -7f) }, new[] { 25f, 25f }),
            new Spec("Prof_Marsh", MainBlock, 2, new[] { new Vector3(26f, 0f, -1.5f), new Vector3(25f, 0f, -1.5f) }, new[] { 25f, 25f }),
        };

        private static readonly Dictionary<string, Vector3[]> SafePoints = new Dictionary<string, Vector3[]>
        {
            { Amphi, new[] { new Vector3(-10.5f, -2.5f, 1.5f), new Vector3(10.5f, -2.5f, 1.5f), new Vector3(-11f, 0f, 19f), new Vector3(11f, 0f, 19f) } },
            { Library, new[] { new Vector3(-11f, 0f, 58.5f), new Vector3(11f, 0f, 58.5f), new Vector3(-13.5f, 0f, 72.5f),
                new Vector3(13.5f, 0f, 76.5f), new Vector3(-14f, LibraryBuilder.GalleryHeight, 80f) } },
            { MainBlock, new[] { new Vector3(31f, 0f, -11f), new Vector3(31f, 0f, 3f), new Vector3(18f, 0f, 3f) } },
        };

        private static readonly Dictionary<string, string[]> ZoneGuards = new Dictionary<string, string[]>
        {
            { Amphi, new string[0] },
            { Library, new[] { "Guard_Library_Hall", GuardSetupTool.ArchivistName } },
            { MainBlock, new[] { GuardSetupTool.MeetingOfficerName, "Guard_EastCorridor" } },
        };

        private static Spec Student(string name, string zone, Vector3 a, Vector3 b, float waitA, float waitB) =>
            new Spec(name, zone, 0, new[] { a, b }, new[] { waitA, waitB });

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
            GameObject studentPrefab = CivilianPrefabBuilder.Build(CharacterModelKit.Student, profile, noise, alert);
            GameObject studentPrefabB = CivilianPrefabBuilder.Build(CharacterModelKit.Student, profile, noise, alert, 1);
            GameObject janitorPrefab = CivilianPrefabBuilder.Build(CharacterModelKit.Janitor, profile, noise, alert);
            CivilianProfile professor = CivilianRecognitionSetup.ProfessorProfile(profile);
            GameObject professorPrefab = CivilianPrefabBuilder.Build(CharacterModelKit.Student, professor, noise, alert, 2);
            int studentCount = 0;

            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;
            Transform npcs = EditorAssetUtils.FindOrCreateRoot("NPCs").transform;
            Transform group = GreyboxKit.Group(npcs, "Civilians");
            Transform cameraTransform = EditorAssetUtils.FindOrCreateRoot("Main Camera").transform;

            foreach (Spec spec in Civilians)
            {
                Transform markers = level.Find($"{spec.Zone}/Markers");
                if (markers == null) continue;
                Transform civMarkers = GreyboxKit.Group(markers, "Civilians");
                PatrolRoute route = BuildRoute(civMarkers, spec);
                Transform[] safe = BuildSafePoints(civMarkers, spec.Zone);
                GuardBrain[] guards = FindGuards(npcs, spec.Zone);
                GameObject prefab = spec.Look == 1 ? janitorPrefab : spec.Look == 2 ? professorPrefab
                    : studentCount++ % 2 == 0 ? studentPrefab : studentPrefabB;
                Place(spec, prefab, group, route, safe, guards, target, cameraTransform);
            }

            CivilianRecognitionSetup.Wire(group, classmate);
            CheckRoutes(level);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] {Civilians.Length} civilians placed in the Amphitheatre, the Library and the meeting room.");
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
                profile.suspicionFillRate = 0.9f;
                profile.suspicionDrainRate = 0.3f;
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
            }
            return profile;
        }

        private static PatrolRoute BuildRoute(Transform civMarkers, Spec spec)
        {
            Transform routeGroup = GreyboxKit.Group(civMarkers, $"Route_{spec.Name}");
            for (int i = 0; i < spec.Points.Length; i++)
                GreyboxKit.Marker(routeGroup, $"Point_{i}", spec.Points[i], 0f, GreyboxKit.MarkerColor.Teal);
            return GuardSetupTool.SetUpRoute(routeGroup, spec.Waits);
        }

        private static Transform[] BuildSafePoints(Transform civMarkers, string zone)
        {
            Transform safeGroup = GreyboxKit.Group(civMarkers, "SafePoints");
            Vector3[] points = SafePoints[zone];
            var result = new Transform[points.Length];
            for (int i = 0; i < points.Length; i++)
                result[i] = GreyboxKit.Marker(safeGroup, $"Safe_{i}", points[i], 0f, GreyboxKit.MarkerColor.Green);
            return result;
        }

        private static GuardBrain[] FindGuards(Transform npcs, string zone)
        {
            var guards = new List<GuardBrain>();
            foreach (string name in ZoneGuards[zone])
            {
                Transform guard = npcs.Find(name);
                if (guard != null) guards.Add(guard.GetComponent<GuardBrain>());
            }
            return guards.ToArray();
        }

        private static void Place(Spec spec, GameObject prefab, Transform parent, PatrolRoute route, Transform[] safe,
            GuardBrain[] guards, StealthTarget target, Transform cameraTransform)
        {
            Transform existing = parent.Find(spec.Name);
            if (existing != null) Object.DestroyImmediate(existing.gameObject); // the prefab may have changed
            var civilian = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            civilian.name = spec.Name;
            Vector3 start = route.GetPosition(0);
            Vector3 toNext = route.GetPosition(1) - start;
            toNext.y = 0f;
            civilian.transform.SetPositionAndRotation(start, Quaternion.LookRotation(toNext));

            var brain = civilian.GetComponent<CivilianBrain>();
            EditorAssetUtils.Wire(brain, ("target", target), ("route", route));
            EditorAssetUtils.WireArray(brain, "safePoints", safe);
            EditorAssetUtils.WireArray(brain, "guards", guards);
            EditorAssetUtils.Wire(civilian.GetComponent<VisionSensor>(), ("target", target));
            EditorAssetUtils.Wire(civilian.GetComponentInChildren<CivilianAlertMark>(), ("cameraTransform", cameraTransform));
        }

        private static void CheckRoutes(Transform level)
        {
            var path = new NavMeshPath();
            foreach (Spec spec in Civilians)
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
