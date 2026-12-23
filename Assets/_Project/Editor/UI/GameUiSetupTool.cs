// Edit-mode tool. Menu: AXIOM/Setup/5. Build Game State, HUD and Menus (Academy).
//   1. Checkpoints at the Amphitheatre spawn, the Courtyard and Library entrances (trigger boxes under "Checkpoints").
//   2. GameStateManager and CheckpointManager on "Systems", wired to the player.
//   3. EventSystem using the project's Input Actions asset.
//   4. "UI" root: HUD canvas (health bar, damage flash) and menu canvas (Pause, Settings, Game Over).
// Saves Academy.unity. Safe to run again: existing objects are reused; the UI is built only if it is missing
// (delete the "UI" object to rebuild it).
using System.Linq;
using Axiom.Core;
using Axiom.Player;
using Axiom.UI;
using Axiom.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Axiom.EditorTools
{
    public static class GameUiSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string InputActionsPath = "Assets/_Project/Data/Input/InputSystem_Actions.inputactions";

        [MenuItem("AXIOM/Setup/5. Build Game State, HUD and Menus (Academy)")]
        public static void Run()
        {
            if (!UiKit.EnsureTmpEssentials()) return;
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }

            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            InputActionReference pause = AssetDatabase.LoadAllAssetsAtPath(InputActionsPath).OfType<InputActionReference>()
                .FirstOrDefault(r => r.action != null && r.action.name == "Pause" && r.action.actionMap.name == "Player");
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            if (pause == null || !player.TryGetComponent(out PlayerHealth health))
            {
                Debug.LogError("[AXIOM] Missing Pause action or PlayerHealth. Run setup steps 2 and 4 first.");
                return;
            }

            Checkpoint[] checkpoints = BuildCheckpoints(EditorAssetUtils.FindOrCreateRoot("Level").transform);
            GameStateManager gameState = SetUpSystems(player, health, pause, checkpoints);
            EventSystem eventSystem = UiKit.EventSystem(actions);

            if (EditorAssetUtils.FindOrCreateRoot("UI").transform.childCount == 0)
                BuildUi(EditorAssetUtils.FindOrCreateRoot("UI").transform, gameState, health, eventSystem);
            else
                Debug.Log("[AXIOM] 'UI' already exists and was kept. Delete it to rebuild the HUD and menus.");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Game state, checkpoints, HUD and menus built.");
        }

        private static Checkpoint[] BuildCheckpoints(Transform level)
        {
            Transform root = EditorAssetUtils.FindOrCreateRoot("Checkpoints").transform;
            return new[]
            {
                CreateCheckpoint(root, "Checkpoint_Amphitheatre", "amphitheatre",
                    level.Find("Zone1_Amphitheatre/Markers/PlayerSpawn"), new Vector3(3f, 2.5f, 3f)),
                CreateCheckpoint(root, "Checkpoint_Dorm", "dorm",
                    level.Find("Zone1b_MainBlock/Markers/Checkpoint_Dorm"), new Vector3(3f, 2.5f, 3f)),
                CreateCheckpoint(root, "Checkpoint_Courtyard", "courtyard",
                    level.Find("Zone2_Courtyard/Markers/Checkpoint_Courtyard"), new Vector3(8f, 3f, 2.5f)),
                // As wide as the hall: the stairs start beside the door, so a narrow box could be walked past.
                CreateCheckpoint(root, "Checkpoint_Library", "library",
                    level.Find("Zone3_Library/Markers/Checkpoint_Library"), new Vector3(31f, 3f, 2.5f)),
                CreateCheckpoint(root, "Checkpoint_Lab", "lab",
                    level.Find("Zone4_Lab/Markers/Checkpoint_Lab"), new Vector3(4f, 3f, 2.5f)),
                CreateCheckpoint(root, "Checkpoint_ServiceWalk", "servicewalk",
                    level.Find("Zone4b_ServiceWalk/Markers/Checkpoint_ServiceWalk"), new Vector3(3f, 3f, 4f)),
                CreateCheckpoint(root, "Checkpoint_Tower", "tower",
                    level.Find("Zone5_Tower/Markers/Checkpoint_Tower"), new Vector3(16f, 3f, 2.5f)),
            };
        }

        // A trigger box at a marker; the marker's position and facing become the respawn point.
        private static Checkpoint CreateCheckpoint(Transform parent, string name, string id, Transform marker, Vector3 size)
        {
            Transform t = EditorAssetUtils.FindOrCreateChild(parent, name);
            t.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            t.SetPositionAndRotation(marker.position, marker.rotation);

            var box = EditorAssetUtils.GetOrAdd<BoxCollider>(t.gameObject);
            box.isTrigger = true;
            box.size = size;
            box.center = new Vector3(0f, size.y * 0.5f, 0f);

            var checkpoint = EditorAssetUtils.GetOrAdd<Checkpoint>(t.gameObject);
            var so = new SerializedObject(checkpoint);
            so.FindProperty("id").stringValue = id;
            so.ApplyModifiedPropertiesWithoutUndo();
            return checkpoint;
        }

        private static GameStateManager SetUpSystems(GameObject player, PlayerHealth health, InputActionReference pause,
            Checkpoint[] checkpoints)
        {
            GameObject systems = EditorAssetUtils.FindOrCreateRoot("Systems");
            var cursorLock = EditorAssetUtils.GetOrAdd<CursorLockController>(systems);
            var checkpointManager = EditorAssetUtils.GetOrAdd<CheckpointManager>(systems);
            var gameState = EditorAssetUtils.GetOrAdd<GameStateManager>(systems);

            var so = new SerializedObject(checkpointManager);
            SerializedProperty list = so.FindProperty("checkpoints");
            list.arraySize = checkpoints.Length;
            for (int i = 0; i < checkpoints.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = checkpoints[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorAssetUtils.Wire(checkpointManager, ("player", player.GetComponent<CharacterController>()),
                ("cameraLook", player.GetComponentInChildren<PlayerCameraLook>()));

            EditorAssetUtils.Wire(gameState, ("pauseAction", pause), ("playerHealth", health),
                ("playerInput", player.GetComponent<PlayerInputReader>()), ("cursorLock", cursorLock),
                ("checkpoints", checkpointManager));
            return gameState;
        }

        private static void BuildUi(Transform uiRoot, GameStateManager gameState, PlayerHealth health, EventSystem eventSystem)
        {
            // HUD (sorting order 0)
            Canvas hud = UiKit.ScreenCanvas(uiRoot, "HUD_Canvas", 0);
            BuildDamageFlash(hud.transform, health);
            BuildHealthBar(hud.transform, health);

            // Menus above the HUD (sorting order 10)
            Canvas menus = UiKit.ScreenCanvas(uiRoot, "Menu_Canvas", 10);

            BuildPauseAndSettings(menus.transform, gameState, eventSystem);
        }

        private static void BuildGameOver(Transform menus, GameStateManager gameState, EventSystem eventSystem)
        {
            MenuBuilder.Panel overPanel = MenuBuilder.Build(menus, "GameOverMenu", "menu.game_over", new Color32(0xD8, 0x4B, 0x3E, 0xFF),
                true, new Color(0.08f, 0.02f, 0.02f, 0.85f), ("LastCheckpoint", "menu.last_checkpoint"),
                ("Restart", "menu.restart"), ("MainMenu", "menu.main_menu"));
            var gameOver = overPanel.Root.AddComponent<GameOverView>();
            WirePanel(gameOver, overPanel, eventSystem);
            EditorAssetUtils.Wire(gameOver, ("gameState", gameState), ("checkpointButton", overPanel.Buttons[0]),
                ("restartButton", overPanel.Buttons[1]), ("mainMenuButton", overPanel.Buttons[2]));

            // Hidden in edit mode too, so the Game view is clear (the views also hide themselves in Awake).
            overPanel.Group.alpha = 0f;
        }

        // Pause menu plus the settings panel and Controls page it opens, and Game Over. Also used by "12. Add Settings Menu" to rebuild them.
        public static void BuildPauseAndSettings(Transform menus, GameStateManager gameState, EventSystem eventSystem)
        {
            var volume = AudioMixerBuilder.LoadOrCreateVolumeSettings(AudioMixerBuilder.LoadOrCreateMixer());
            MenuBuilder.Panel pausePanel = MenuBuilder.Build(menus, "PauseMenu", "menu.paused", UiKit.Ink, false,
                new Color(0f, 0f, 0f, 0.6f), ("Resume", "menu.resume"), ("Settings", "menu.settings"), ("Controls", "menu.controls"),
                ("RestartFromCheckpoint", "menu.restart_checkpoint"), ("MainMenu", "menu.main_menu"));
            SettingsMenuView settings = SettingsMenuBuilder.Build(menus, volume, eventSystem, gameState,
                new Color(0f, 0f, 0f, 0.6f));
            MenuPageView controls = ControlsMenuBuilder.Build(menus, eventSystem, gameState, new Color(0f, 0f, 0f, 0.6f));

            var pause = pausePanel.Root.AddComponent<PauseMenuView>();
            WirePanel(pause, pausePanel, eventSystem);
            EditorAssetUtils.Wire(pause, ("gameState", gameState), ("resumeButton", pausePanel.Buttons[0]),
                ("settingsButton", pausePanel.Buttons[1]), ("settings", settings),
                ("controlsButton", pausePanel.Buttons[2]), ("controls", controls),
                ("checkpointButton", pausePanel.Buttons[3]), ("mainMenuButton", pausePanel.Buttons[4]));
            pausePanel.Group.alpha = 0f; // hidden in edit mode too, so the Game view is clear
            BuildGameOver(menus, gameState, eventSystem);
        }

        public static void WirePanel(MenuPanel view, MenuBuilder.Panel panel, EventSystem eventSystem)
        {
            EditorAssetUtils.Wire(view, ("group", panel.Group), ("firstSelected", panel.Buttons[0]), ("eventSystem", eventSystem));
        }

        // Also called by step 12, which keeps the rest of the HUD.
        public static void BuildHealthBar(Transform hud, PlayerHealth health)
        {
            Transform old = hud.Find("HealthBar");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            UnityEngine.UI.Image frame = UiKit.Image(hud, "HealthBar", Color.clear);
            UiKit.Place(frame.rectTransform, Vector2.zero, Vector2.zero, new Vector2(48f, 48f), new Vector2(400f, 42f));
            UnityEngine.UI.Image background = UiKit.Image(frame.transform, "Background", UiKit.Ink);
            UiKit.Stretch(background.rectTransform, 5f);
            UnityEngine.UI.Image fill = UiKit.Image(background.transform, "Fill", UiKit.Blood);
            UiKit.Stretch(fill.rectTransform);
            UiKit.Stretch(UiSkin.Dress(UiKit.Image(frame.transform, "Rim", Color.white), "UI_Bar", border: 0.85f).rectTransform);

            var label = UiKit.LocalText(frame.transform, "Label", "hud.health", 22f, UiKit.Paper,
                TMPro.TextAlignmentOptions.BottomLeft, TMPro.FontStyles.Bold);
            UiKit.Place(label.rectTransform, new Vector2(0f, 1f), Vector2.zero, new Vector2(0f, 6f), new Vector2(380f, 30f));

            var view = frame.gameObject.AddComponent<HealthBarView>();
            EditorAssetUtils.Wire(view, ("health", health), ("fill", fill.rectTransform));
        }

        private static void BuildDamageFlash(Transform hud, PlayerHealth health)
        {
            UnityEngine.UI.Image flash = UiKit.Image(hud, "DamageFlash", new Color(UiKit.Blood.r, UiKit.Blood.g, UiKit.Blood.b, 1f));
            UiKit.Stretch(flash.rectTransform);
            var group = flash.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            var view = flash.gameObject.AddComponent<DamageFlashView>();
            EditorAssetUtils.Wire(view, ("health", health), ("flash", group));
        }
    }
}
