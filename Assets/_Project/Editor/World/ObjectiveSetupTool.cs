// Edit-mode tool. Menu: AXIOM/Setup/14. Add Objectives and Gates (Academy).
//   1. Rebuilds the level (step 3) first (step 15 skips this, it has just built it).
//   2. Objective assets in Data/Objectives and an ObjectiveManager on "Systems" listing them in order:
//      leave the amphitheatre -> release the gate winch -> enter the Great Library -> find Lenz's notes (3)
//      -> take the archive key -> unlock the archive -> release the Laboratory bolt -> enter the Laboratory
//      -> cut the lab power -> open the panel door (in the blackout) -> overload the capacitor -> enter the tower
//      -> take the HELIOS plans -> broadcast the manifesto (general alarm) -> escape from the roof (Victory).
//   3. Gameplay objects under each zone's "Gameplay" group (the level tool never touches them):
//      Amphitheatre and Courtyard: objective triggers, the gate winch lever in the east arcade (under a gold
//      lamp: using it means standing in light), the Library gate (ZoneGate, its barrier sinks into the ground).
//      Library: see LibraryGameplayBuilder. Laboratory: see LabGameplayBuilder. Tower: see TowerGameplayBuilder.
//      GameStateManager gets the ObjectiveManager: the last objective done = Victory.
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
        public static void Run() => Build(true);

        public static void Build(bool rebuildLevel)
        {
            if (rebuildLevel) AcademyGreyboxTool.Run(); // opens Academy, rebuilds geometry, saves
            var scene = EditorSceneManager.GetActiveScene();
            SoundLibraryBuilder.Build(); // import settings for the new clips

            ObjectiveData book = Objective(PrologueSetupTool.BookObjectiveName,
                "Professor Lenz slipped something into your book. Take it from your desk.");
            ObjectiveData leave = Objective("01_LeaveAmphitheatre", "Slip out of the amphitheatre into the courtyard.");
            ObjectiveData winch = Objective("02_ReleaseGateWinch",
                "The Library gate is barred. Release the gate winch in the east arcade.");
            ObjectiveData enter = Objective("03_EnterLibrary", "Enter the Great Library.");
            var library = new LibraryGameplayBuilder.Objectives(
                Objective("04_FindLenzNotes", "Find Professor Lenz's hidden notes: his desk, and the reading galleries upstairs.", 3),
                Objective("05_TakeArchiveKey",
                    "The notes point to the sealed archive. The archivist on the galleries carries its key: take him down from behind."),
                Objective("06_UnlockArchive", "Unlock the archive door beneath the north gallery."),
                Objective("07_ReleaseLabBolt", "Throw the bolt release at the back of the archive to open the Laboratory wing."),
                Objective("08_EnterLaboratory", "Enter the Laboratory wing."));
            var lab = new LabGameplayBuilder.Objectives(
                Objective("09_CutLabPower",
                    "The capacitor sits behind a panel door with a magnetic lock. Cut the wing's power at the fuse box on the west wall."),
                Objective("10_OpenPanelDoor",
                    "The lock is dead while the power is out. Open the panel door before the guards restore it."),
                Objective("11_OverloadCapacitor", "Overload the HELIOS capacitor at its console, then get clear."),
                Objective("12_EnterClockTower", "The tower door is open. Get into the Clock Tower."));
            var tower = new TowerGameplayBuilder.Objectives(
                Objective("13_TakeHeliosPlans", "Climb to the first gallery and take the HELIOS plans."),
                Objective("14_BroadcastManifesto",
                    "Broadcast the manifesto from the radio console under the clock face. Every guard will come."),
                Objective("15_EscapeRoof", "General alarm! Get up to the roof and escape before they reach you."));
            AssetDatabase.SaveAssets();

            GameObject systems = EditorAssetUtils.FindOrCreateRoot("Systems");
            if (!systems.TryGetComponent(out CheckpointManager checkpoints))
            {
                Debug.LogError("[AXIOM] No CheckpointManager on Systems. Run setup step 5 first.");
                return;
            }
            var manager = EditorAssetUtils.GetOrAdd<ObjectiveManager>(systems);
            EditorAssetUtils.Wire(manager, ("checkpoints", checkpoints));
            EditorAssetUtils.WireArray(manager, "sequence", new Object[]
                {
                    book, leave, winch, enter, library.Notes, library.Key, library.Unlock, library.Bolt, library.EnterLab,
                    lab.CutPower, lab.OpenPanel, lab.Overload, lab.EnterTower, tower.Plans, tower.Broadcast, tower.Escape
                });
            var noise = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>(NoiseChannelPath);

            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;
            Transform amphi = Gameplay(level, AmphitheatreBuilder.RootName);
            Transform yard = Gameplay(level, CourtyardBuilder.RootName);
            PrologueSetupTool.BuildBook(amphi, manager, book);
            Trigger(amphi, "ObjectiveTrigger_LeaveAmphitheatre", new Vector3(0f, 1.2f, 19.4f), new Vector3(3f, 2.4f, 1.2f), manager, leave);
            WorldPropsBuilder.BuildLever(yard, "GateWinch", new Vector3(18.9f, 0f, 55.35f), 180f, manager, winch, "RELEASE WINCH", Gold);
            WorldPropsBuilder.BuildDoor(yard, "LibraryGate", new Vector3(0f, 0f, 56.25f),
                new WorldPropsBuilder.DoorSpec(new Vector3(3.2f, 5.4f, 0.3f), "Concordat", new Vector3(0f, -5.6f, 0f), 3f, 14f, true),
                manager, winch, noise);
            Trigger(yard, "ObjectiveTrigger_EnterLibrary", new Vector3(0f, 1.2f, 58f), new Vector3(4f, 2.4f, 1.5f), manager, enter);
            LibraryGameplayBuilder.Build(Gameplay(level, LibraryBuilder.RootName), manager, library, noise, Gold);
            LabGameplayBuilder.Build(Gameplay(level, LabBuilder.RootName), manager, lab, noise);
            TowerGameplayBuilder.Build(Gameplay(level, TowerBuilder.RootName), manager, tower);
            if (systems.TryGetComponent(out GameStateManager gameState)) EditorAssetUtils.Wire(gameState, ("objectives", manager));

            PlayerInteractor interactor = SetUpPlayer();
            if (interactor != null) ObjectiveHudBuilder.Build(manager, interactor);

            AcademyGreyboxTool.RebakeNavMesh();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Objectives, interactables, gates, zone gameplay and objective HUD added.");
        }

        private static ObjectiveData Objective(string name, string text, int count = 1)
        {
            if (!AssetDatabase.IsValidFolder(ObjectiveFolder)) AssetDatabase.CreateFolder("Assets/_Project/Data", "Objectives");
            var objective = EditorAssetUtils.LoadOrCreate<ObjectiveData>($"{ObjectiveFolder}/{name}.asset");
            var so = new SerializedObject(objective);
            so.FindProperty("text").stringValue = text;
            so.FindProperty("count").intValue = count;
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

        public static void Trigger(Transform parent, string name, Vector3 position, Vector3 size, ObjectiveManager manager,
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
