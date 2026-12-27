// Edit-mode tool. Menu: AXIOM/Setup/6. Build Main Menu Scene, and 33. Rebuild Main Menu (builds the canvas again).
// Opens MainMenu.unity and builds: the moving night picture of the Academy (MenuBackdropBuilder), the title, the buttons
// driven by MainMenuView, the small demo button (DemoMenuBuilder), the difficulty page that follows Start, the settings, controls and credits pages, and an "Audio" object that loads the saved volumes.
// Saves the scene and returns to Academy.unity.
// The canvas is built only if it is missing (delete "MainMenu_Canvas" to rebuild it, or pass rebuild: true).
using Axiom.Audio;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Axiom.EditorTools
{
    public static class MainMenuSetupTool
    {
        private const float LeftSide = 0.25f; // the menu stands left, the Academy is seen on the right
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string InputActionsPath = "Assets/_Project/Data/Input/InputSystem_Actions.inputactions";

        [MenuItem("AXIOM/Setup/6. Build Main Menu Scene")]
        public static void Run() => Run(rebuild: false);

        [MenuItem("AXIOM/Setup/33. Rebuild Main Menu")]
        public static void Rebuild() => Run(rebuild: true);

        public static void Run(bool rebuild)
        {
            if (!UiKit.EnsureTmpEssentials()) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);

            GameObject cameraGo = EditorAssetUtils.FindOrCreateRoot("Main Camera");
            if (cameraGo.TryGetComponent(out Camera menuCamera))
            {
                menuCamera.clearFlags = CameraClearFlags.SolidColor;
                menuCamera.backgroundColor = UiKit.Night;
            }

            EventSystem eventSystem = UiKit.EventSystem(AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath));
            VolumeSettings volume = AudioMixerBuilder.LoadOrCreateVolumeSettings(AudioMixerBuilder.LoadOrCreateMixer());
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<VolumeStartup>(EditorAssetUtils.FindOrCreateRoot("Audio")),
                ("settings", volume), ("options", SettingsMenuBuilder.LoadOrCreateOptions())); // the saved quality level

            GameObject existing = null;
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == "MainMenu_Canvas") existing = root;
            if (existing != null && rebuild) Object.DestroyImmediate(existing);
            if (existing == null || rebuild) BuildMenu(eventSystem, volume);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            Debug.Log("[AXIOM] Main menu scene built.");
        }

        private static void BuildMenu(EventSystem eventSystem, VolumeSettings volume)
        {
            Canvas canvas = UiKit.ScreenCanvas(null, "MainMenu_Canvas", 0);

            MenuBackdropBuilder.Build(canvas.transform);
            var dim = new Color(0.03f, 0.04f, 0.09f, 0.72f); // behind the pages: the night picture stays visible

            RectTransform menu = UiKit.Stretch(UiKit.Rect(canvas.transform, "MainMenu"));
            var group = menu.gameObject.AddComponent<CanvasGroup>();
            var left = new Vector2(LeftSide, 0f);

            UnityEngine.UI.Image plate = UiSkin.Dress(UiKit.Image(menu, "TitlePlate", Color.white), "UI_TitlePlate", UiKit.Gold);
            UiKit.Place(plate.rectTransform, left + new Vector2(0f, 0.81f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 263f));
            TextMeshProUGUI title = UiKit.LocalText(menu, "Title", "menu.title", 128f, UiKit.Gold, style: FontStyles.Bold);
            UiKit.Place(title.rectTransform, left + new Vector2(0f, 0.795f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 140f));
            TextMeshProUGUI subtitle = UiKit.LocalText(menu, "Subtitle", "menu.subtitle", 40f, UiKit.Paper, style: FontStyles.Italic);
            UiKit.Place(subtitle.rectTransform, left + new Vector2(0f, 0.655f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f, 60f));

            RectTransform column = UiKit.ButtonColumn(menu, "Buttons", 12f);
            UiKit.Place(column, left + new Vector2(0f, 0.6f), new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero);
            var fitter = column.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>(); // as wide as the longest button
            fitter.horizontalFit = fitter.verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
            UiLayout.Min(column.gameObject, 420f);
            UnityEngine.UI.Button start = UiKit.Button(column, "StartButton", "menu.start");
            UnityEngine.UI.Button resume = UiKit.Button(column, "ContinueButton", "menu.continue");
            UnityEngine.UI.Button settingsButton = UiKit.Button(column, "SettingsButton", "menu.settings");
            UnityEngine.UI.Button controlsButton = UiKit.Button(column, "ControlsButton", "menu.controls");
            UnityEngine.UI.Button creditsButton = UiKit.Button(column, "CreditsButton", "menu.credits");
            UnityEngine.UI.Button quit = UiKit.Button(column, "QuitButton", "menu.quit");

            UiLayout.Apply(column);

            UnityEngine.UI.Button demo = DemoMenuBuilder.Button(menu, LeftSide);

            TextMeshProUGUI footer = UiKit.LocalText(menu, "Footer", "menu.footer", 22f,
                new Color(UiKit.Paper.r, UiKit.Paper.g, UiKit.Paper.b, 0.6f));
            UiKit.Place(footer.rectTransform, left, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(700f, 40f));

            SettingsMenuView settings = SettingsMenuBuilder.Build(canvas.transform, volume, eventSystem, null, dim);
            DifficultyMenuView difficulty = DifficultyMenuBuilder.Build(canvas.transform, eventSystem, dim);
            MenuPageView controls = ControlsMenuBuilder.Build(canvas.transform, eventSystem, null, dim);
            MenuPageView credits = CreditsMenuBuilder.Build(canvas.transform, eventSystem, dim);

            var view = menu.gameObject.AddComponent<MainMenuView>();
            GameUiSetupTool.WirePanel(view, new MenuBuilder.Panel(menu.gameObject, group,
                new[] { start, resume, settingsButton, quit }), eventSystem);
            EditorAssetUtils.Wire(view, ("startButton", start), ("continueButton", resume), ("quitButton", quit),
                ("settingsButton", settingsButton), ("settings", settings), ("difficultyMenu", difficulty),
                ("controlsButton", controlsButton), ("creditsButton", creditsButton), ("controls", controls), ("credits", credits),
                ("demoButton", demo), ("demo", DemoMenuBuilder.Player()));
        }
    }
}
