// Edit-mode tool. Menu: AXIOM/Setup/14. Add Objectives and Gates (Academy).
//   1. Rebuilds the level (step 3) first (step 15 skips this, it has just built it).
//   2. Objective assets in Data/Objectives and an ObjectiveManager on "Systems" listing them in order:
//      REDESIGN_PLAN §8.2 (texts §9.1, plain B2 English): take Lenz's lens -> put on the mask in the dormitory ->
//      leave the main block by the west door -> cross the theatre into the Courtyard -> release the gate winch ->
//      enter the Library -> Lenz's notes (3) -> archive key -> unlock the archive -> bolt release -> enter the
//      Laboratory -> cut the power -> panel door -> overload the capacitor -> back to the Courtyard by the Service
//      Walk -> enter the Clock Tower -> HELIOS plans -> broadcast (general alarm) -> escape from the roof (Victory).
//   3. Gameplay objects under each zone's "Gameplay" group (the level tool never touches them):
//      Amphitheatre and Courtyard: objective triggers, the gate winch lever in the east arcade (under a gold
//      lamp: using it means standing in light), the Library gate (ZoneGate, its barrier sinks into the ground and comes
//      up again behind the player: GateShutsBehindPlayer).
//      Library: see LibraryGameplayBuilder. Laboratory: see LabGameplayBuilder. Tower: see TowerGameplayBuilder.
//      GameStateManager gets the ObjectiveManager: the last objective done = Victory.
//   4. PlayerInteractor on the player; HUD objective text (top left) and interact prompt (lower middle).
// Re-bakes the NavMesh and saves Academy.unity. Safe to run again (gameplay objects are rebuilt). Run from the menu
// it also rebuilds the prologue (step 23), whose Timeline binds the lens in the rebuilt book.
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
            Build(true);
            // The prologue's Timeline and director point at the lens in Lenz's book, which this step has just rebuilt:
            // build the prologue again so they point at the new one (step 15 does this as its step 23).
            if (GameObject.Find("Prologue") != null) PrologueSetupTool.Run();
        }

        public static void Build(bool rebuildLevel)
        {
            if (rebuildLevel) AcademyGreyboxTool.Run(); // opens Academy, rebuilds geometry, saves
            var scene = EditorSceneManager.GetActiveScene();
            SoundLibraryBuilder.Build(); // import settings for the new clips

            DeleteOldObjectives();
            ObjectiveData book = Objective(PrologueSetupTool.BookObjectiveName,
                "Professor Lenz left something in your book. Pick it up from your desk.");
            ObjectiveData mask = Objective("01_PutOnMask",
                "Go to your dormitory room at the end of the east corridor. Tonight, Lucian becomes AXIOM.");
            ObjectiveData leave = Objective("02_LeaveMainBlock",
                "Cross the professors' corridor without being seen. Leave through the west door.");
            ObjectiveData courtyard = Objective("03_EnterCourtyard",
                "Cross the old open-air theatre. Enter the courtyard through the west gate.");
            ObjectiveData winch = Objective("04_ReleaseGateWinch",
                "The Library gate is locked. Release the gate winch in the east arcade.");
            ObjectiveData enter = Objective("05_EnterLibrary", "Enter the Great Library.");
            var library = new LibraryGameplayBuilder.Objectives(
                Objective("06_FindLenzNotes", "Find Professor Lenz's hidden notes: one on his desk, two on the reading galleries upstairs.", 3),
                Objective("07_TakeArchiveKey",
                    "The archivist on the gallery carries the archive key. Knock him out from behind, or use the Mesmer Lens on him."),
                Objective("08_UnlockArchive", "Unlock the archive door under the north gallery."),
                Objective("09_ReleaseLabBolt", "Pull the bolt release at the back of the archive. It opens the Laboratory wing."),
                Objective("10_EnterLaboratory", "Enter the Laboratory wing."));
            var lab = new LabGameplayBuilder.Objectives(
                Objective("11_CutLabPower",
                    "A magnetic lock seals the capacitor hall. Cut the power at the fuse box on the west wall."),
                Objective("12_OpenPanelDoor", "The lock has no power now. Open the panel door before the guards switch it back on."),
                Objective("13_OverloadCapacitor", "Overload the HELIOS capacitor at its console. Then get away before it blows."));
            ObjectiveData back = Objective("14_ReturnToCourtyard",
                "Leave by the east service door. Follow the outer wall back to the courtyard.");
            var tower = new TowerGameplayBuilder.Objectives(lab.Overload,
                Objective("15_EnterClockTower", "Get into the Clock Tower."),
                Objective("16_TakeHeliosPlans", "Climb to the first gallery and take the HELIOS plans."),
                Objective("17_BroadcastManifesto",
                    "Broadcast the manifesto from the radio under the clock face. Every guard will hear it."),
                Objective("18_EscapeRoof", "The general alarm is ringing. Climb to the roof and escape."));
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
                    book, mask, leave, courtyard, winch, enter, library.Notes, library.Key, library.Unlock, library.Bolt,
                    library.EnterLab, lab.CutPower, lab.OpenPanel, lab.Overload, back, tower.EnterTower, tower.Plans,
                    tower.Broadcast, tower.Escape
                });
            var noise = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>(NoiseChannelPath);

            ObjectiveHudBuilder.BuildNoteView(); // before the notes, which point to it
            Transform level = EditorAssetUtils.FindOrCreateRoot("Level").transform;
            Transform amphi = Gameplay(level, AmphitheatreBuilder.RootName);
            Transform yard = Gameplay(level, CourtyardBuilder.RootName);
            PrologueSetupTool.BuildBook(amphi, manager, book);
            MainBlockGameplayBuilder.Build(Gameplay(level, MainBlockBuilder.RootName), manager, mask, leave, noise);
            Trigger(yard, "ObjectiveTrigger_EnterCourtyard", CourtyardBuilder.WestGate + new Vector3(1.5f, 1.2f, 0f),
                new Vector3(1.2f, 2.4f, 4f), manager, courtyard);
            WorldPropsBuilder.BuildLever(yard, "GateWinch", new Vector3(18.9f, 0f, 55.35f), 180f, manager, winch, "RELEASE WINCH", Gold);
            GameObject libraryGate = WorldPropsBuilder.BuildDoor(yard, "LibraryGate", new Vector3(0f, 0f, 56.25f),
                new WorldPropsBuilder.DoorSpec(new Vector3(3.2f, 5.4f, 0.3f), "Concordat", new Vector3(0f, -5.6f, 0f), 3f, 14f, true),
                manager, winch, noise);
            var shuts = libraryGate.AddComponent<GateShutsBehindPlayer>();
            EditorAssetUtils.Wire(shuts, ("objectives", manager), ("closesAfter", enter), ("gate", libraryGate.GetComponent<ZoneGate>()),
                ("player", EditorAssetUtils.FindOrCreateRoot("Player").transform));
            EditorAssetUtils.SetInt(shuts, "bodies", LayerMask.GetMask("Player", "NPC", "Unconscious"));
            Trigger(yard, "ObjectiveTrigger_EnterLibrary", new Vector3(0f, 1.2f, 58f), new Vector3(4f, 2.4f, 1.5f), manager, enter);
            LibraryGameplayBuilder.Build(Gameplay(level, LibraryBuilder.RootName), manager, library, noise, Gold);
            LabGameplayBuilder.Build(Gameplay(level, LabBuilder.RootName), manager, lab, noise);
            Trigger(Gameplay(level, ServiceWalkBuilder.RootName), "ObjectiveTrigger_ReturnToCourtyard",
                new Vector3(22.4f, 1.2f, ServiceWalkBuilder.SouthEnd + 1.5f), new Vector3(11f, 2.4f, 1.2f), manager, back);
            TowerGameplayBuilder.Build(Gameplay(level, TowerBuilder.RootName), manager, tower, noise);
            if (systems.TryGetComponent(out GameStateManager gameState)) EditorAssetUtils.Wire(gameState, ("objectives", manager));

            PlayerInteractor interactor = SetUpPlayer();
            if (interactor != null) ObjectiveHudBuilder.Build(manager, interactor);

            AcademyGreyboxTool.RebakeNavMesh();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Objectives, interactables, gates, zone gameplay and objective HUD added.");
        }

        // The objective assets of the old route (before REDESIGN_PLAN): numbered differently, no longer used.
        private static void DeleteOldObjectives()
        {
            string[] old =
            {
                "01_LeaveAmphitheatre", "02_ReleaseGateWinch", "03_EnterLibrary", "04_FindLenzNotes", "05_TakeArchiveKey",
                "06_UnlockArchive", "07_ReleaseLabBolt", "08_EnterLaboratory", "09_CutLabPower", "10_OpenPanelDoor",
                "11_OverloadCapacitor", "12_EnterClockTower", "13_TakeHeliosPlans", "14_BroadcastManifesto", "15_EscapeRoof",
            };
            foreach (string name in old) AssetDatabase.DeleteAsset($"{ObjectiveFolder}/{name}.asset");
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
