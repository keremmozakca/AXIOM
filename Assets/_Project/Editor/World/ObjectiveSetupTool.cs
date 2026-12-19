// Edit-mode tool. Menu: AXIOM/Setup/14. Add Objectives and Gates (Academy).
//   1. Rebuilds the level (step 3), so the Library gate's old static barrier is gone from the geometry.
//   2. Objective assets in Data/Objectives and an ObjectiveManager on "Systems" listing them in order:
//      leave the amphitheatre -> release the gate winch -> enter the Great Library.
//   3. Gameplay objects under each zone's "Gameplay" group (the level tool never touches them):
//      objective triggers, the gate winch lever in the east arcade (under a gold lamp: using it means standing
//      in light), the Library gate (ZoneGate, its barrier sinks into the ground) and a temporary invisible
//      pocket behind the gate until the Library is built (ROADMAP 1.4).
//   4. PlayerInteractor on the player; HUD objective text (top left) and interact prompt (lower middle).
// Re-bakes the NavMesh and saves Academy.unity. Safe to run again (gameplay objects are rebuilt).
using Axiom.Audio;
using Axiom.Core;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.Player;
using Axiom.UI;
using Axiom.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.EditorTools
{
    public static class ObjectiveSetupTool
    {
        private const string ObjectiveFolder = "Assets/_Project/Data/Objectives";
        private const string NoiseChannelPath = "Assets/_Project/Data/Events/NoiseChannel.asset";
        private static readonly Color Gold = new Color32(0xFF, 0xB8, 0x5C, 0xFF);

        [MenuItem("AXIOM/Setup/14. Add Objectives and Gates (Academy)")]
        public static void Run()
        {
            AcademyGreyboxTool.Run(); // opens Academy, rebuilds geometry, saves
            var scene = EditorSceneManager.GetActiveScene();
            SoundLibraryBuilder.Build(); // import settings for the new clips

            ObjectiveData leave = Objective("01_LeaveAmphitheatre", "Slip out of the amphitheatre into the courtyard.");
            ObjectiveData winch = Objective("02_ReleaseGateWinch",
                "The Library gate is barred. Release the gate winch in the east arcade.");
            ObjectiveData enter = Objective("03_EnterLibrary", "Enter the Great Library.");
            AssetDatabase.SaveAssets();

            GameObject systems = EditorAssetUtils.FindOrCreateRoot("Systems");
            if (!systems.TryGetComponent(out CheckpointManager checkpoints))
            {
                Debug.LogError("[AXIOM] No CheckpointManager on Systems. Run setup step 5 first.");
                return;
            }
            var manager = EditorAssetUtils.GetOrAdd<ObjectiveManager>(systems);
            EditorAssetUtils.Wire(manager, ("checkpoints", checkpoints));
            EditorAssetUtils.WireArray(manager, "sequence", new Object[] { leave, winch, enter });

            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;
            Transform amphi = Gameplay(level, AmphitheatreBuilder.RootName);
            Transform yard = Gameplay(level, CourtyardBuilder.RootName);
            Trigger(amphi, "ObjectiveTrigger_LeaveAmphitheatre", new Vector3(0f, 1.2f, 19.4f), new Vector3(3f, 2.4f, 1.2f), manager, leave);
            WorldPropsBuilder.BuildWinch(yard, manager, winch, Gold);
            WorldPropsBuilder.BuildGate(yard, manager, winch, AssetDatabase.LoadAssetAtPath<NoiseEventChannel>(NoiseChannelPath));
            Trigger(yard, "ObjectiveTrigger_EnterLibrary", new Vector3(0f, 1.2f, 58f), new Vector3(4f, 2.4f, 1.5f), manager, enter);
            WorldPropsBuilder.BuildTempPocket(yard);

            PlayerInteractor interactor = SetUpPlayer();
            if (interactor != null) ObjectiveHudBuilder.Build(manager, interactor);

            AcademyGreyboxTool.RebakeNavMesh();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Objectives, interactables, Library gate and objective HUD added.");
        }

        private static ObjectiveData Objective(string name, string text)
        {
            if (!AssetDatabase.IsValidFolder(ObjectiveFolder)) AssetDatabase.CreateFolder("Assets/_Project/Data", "Objectives");
            var objective = EditorAssetUtils.LoadOrCreate<ObjectiveData>($"{ObjectiveFolder}/{name}.asset");
            var so = new SerializedObject(objective);
            so.FindProperty("text").stringValue = text;
            so.ApplyModifiedPropertiesWithoutUndo();
            return objective;
        }

        // A fresh "Gameplay" group under the zone (rebuilt on every run).
        private static Transform Gameplay(Transform level, string zoneName)
        {
            Transform zone = level.Find(zoneName);
            Transform old = zone.Find("Gameplay");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            return GreyboxKit.Group(zone, "Gameplay");
        }

        private static void Trigger(Transform parent, string name, Vector3 position, Vector3 size, ObjectiveManager manager,
            ObjectiveData objective)
        {
            var go = new GameObject(name) { layer = LayerMask.NameToLayer("Ignore Raycast") };
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = size;
            EditorAssetUtils.Wire(go.AddComponent<ObjectiveTrigger>(), ("objectives", manager), ("objective", objective));
        }

        private static PlayerInteractor SetUpPlayer()
        {
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            if (!player.TryGetComponent(out PlayerInputReader input) || !player.TryGetComponent(out PlayerTakedown takedown))
            {
                Debug.LogError("[AXIOM] Player input or takedown missing. Run setup steps 2 and 10 first.");
                return null;
            }
            var interactor = EditorAssetUtils.GetOrAdd<PlayerInteractor>(player);
            EditorAssetUtils.Wire(interactor, ("input", input), ("takedown", takedown));
            EditorAssetUtils.SetInt(interactor, "blockingLayers", LayerMask.GetMask("Environment", "VisionBlocker"));
            return interactor;
        }
    }
}
