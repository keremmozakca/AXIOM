// Edit-mode tool. Menu: AXIOM/Setup/29. Add Difficulty (Academy).
//   1. Data/Difficulty: the three levels (Easy, Normal, Hard) and DifficultySettings, which lists them. A level that already
//      exists is left alone, so the numbers can be tuned in the Inspector.
//   2. Every NPC profile, the gadget belt, the Volta traps and the hint views get the settings asset.
//   3. DifficultyDirector on "Systems": puts the chosen level into force when the scene loads and at every checkpoint.
// The menu parts are built with the menus: the page after Start by step 6, the settings row by step 12.
// Saves Academy.unity. Safe to run again; step 15 runs it after everything it wires.
using Axiom.AI;
using Axiom.Core;
using Axiom.Gadgets;
using Axiom.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class DifficultySetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string Folder = "Assets/_Project/Data/Difficulty";

        [MenuItem("AXIOM/Setup/29. Add Difficulty (Academy)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            GameObject systems = EditorAssetUtils.FindOrCreateRoot("Systems");
            var belt = Object.FindFirstObjectByType<GadgetBelt>();
            var hint = Object.FindFirstObjectByType<GadgetHintView>();
            var objectiveText = Object.FindFirstObjectByType<ObjectiveTextView>();
            VoltaTrap[] traps = Object.FindObjectsByType<VoltaTrap>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (belt == null || hint == null || objectiveText == null || traps.Length == 0 ||
                !systems.TryGetComponent(out CheckpointManager checkpoints) || !systems.TryGetComponent(out GameStateManager gameState))
            {
                Debug.LogError("[AXIOM] Belt, Volta traps, hints, objective text or checkpoints missing. Run setup steps 5, 14, 18 and 28 first.");
                return;
            }

            DifficultySettings settings = LoadOrCreateSettings();
            int profiles = 0;
            foreach (string guid in AssetDatabase.FindAssets($"t:{nameof(PerceptionProfile)}", new[] { "Assets/_Project/Data" }))
            {
                EditorAssetUtils.Wire(AssetDatabase.LoadAssetAtPath<PerceptionProfile>(AssetDatabase.GUIDToAssetPath(guid)), ("difficulty", settings));
                profiles++;
            }
            AssetDatabase.SaveAssets();

            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<DifficultyDirector>(systems), ("difficulty", settings), ("checkpoints", checkpoints));
            EditorAssetUtils.Wire(belt, ("difficulty", settings));
            EditorAssetUtils.Wire(hint, ("difficulty", settings));
            EditorAssetUtils.Wire(objectiveText, ("difficulty", settings), ("gameState", gameState));
            foreach (VoltaTrap trap in traps) EditorAssetUtils.Wire(trap, ("difficulty", settings));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] Difficulty added: {settings.Count} levels, {profiles} NPC profiles, {traps.Length} Volta traps.");
        }

        public static DifficultySettings LoadOrCreateSettings()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Project/Data", "Difficulty");
            DifficultyProfile easy = Level("Easy", "Guards are slower to notice you and hurt you less. Hints stay on.", p =>
            {
                p.suspicionFill = 0.65f;
                p.guardDamage = 0.6f;
                p.pistolAccuracy = 0.75f;
                p.aimTime = 1.5f;       // 0.8 s -> 1.2 s
                p.voltaDuration = 1.29f; // 7 s -> 9 s
                p.hints = HintMode.Always;
            });
            DifficultyProfile normal = Level("Normal", "The balance the game was made for. A hint goes once you know the gadget.", _ => { });
            DifficultyProfile hard = Level("Hard", "Guards notice you fast and hit hard. Fewer charges after a restart, no hints.", p =>
            {
                p.suspicionFill = 1.3f;
                p.guardDamage = 1.4f;
                p.pistolAccuracy = 1.15f;
                p.aimTime = 0.75f;       // 0.8 s -> 0.6 s
                p.voltaDuration = 0.71f; // 7 s -> 5 s
                p.checkpointCharges = 0.5f;
                p.hints = HintMode.Off;
            });
            var settings = EditorAssetUtils.LoadOrCreate<DifficultySettings>($"{Folder}/DifficultySettings.asset");
            EditorAssetUtils.WireArray(settings, "levels", new Object[] { easy, normal, hard });
            return settings;
        }

        private static DifficultyProfile Level(string name, string description, System.Action<DifficultyProfile> fill)
        {
            string path = $"{Folder}/Difficulty_{name}.asset";
            var profile = AssetDatabase.LoadAssetAtPath<DifficultyProfile>(path);
            if (profile != null) return profile;
            profile = ScriptableObject.CreateInstance<DifficultyProfile>();
            profile.displayName = name;
            profile.description = description;
            fill(profile);
            AssetDatabase.CreateAsset(profile, path);
            return profile;
        }
    }
}
