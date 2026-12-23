// Edit-mode tool. Menu: AXIOM/Setup/6. Build Main Menu Scene.
// Opens MainMenu.unity and builds: a night-blue background, the title, Start / Continue / Settings / Quit buttons
// driven by MainMenuView, the difficulty page that follows Start, the settings panel, and an "Audio" object that loads the saved volumes.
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
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string InputActionsPath = "Assets/_Project/Data/Input/InputSystem_Actions.inputactions";

        [MenuItem("AXIOM/Setup/6. Build Main Menu Scene")]
        public static void Run() => Run(rebuild: false);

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

            UnityEngine.UI.Image background = UiKit.Image(canvas.transform, "MainMenu", UiKit.Night, raycastTarget: true);
            UiKit.Stretch(background.rectTransform);
            var group = background.gameObject.AddComponent<CanvasGroup>();

            TextMeshProUGUI title = UiKit.LocalText(background.transform, "Title", "menu.title", 150f, UiKit.Gold, style: FontStyles.Bold);
            UiKit.Place(title.rectTransform, new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400f, 200f));
            TextMeshProUGUI subtitle = UiKit.LocalText(background.transform, "Subtitle", "menu.subtitle", 44f, UiKit.Paper,
                style: FontStyles.Italic);
            UiKit.Place(subtitle.rectTransform, new Vector2(0.5f, 0.6f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200f, 70f));

            RectTransform column = UiKit.ButtonColumn(background.transform, "Buttons", 18f);
            UiKit.Place(column, new Vector2(0.5f, 0.48f), new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero);
            var fitter = column.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>(); // as wide as the longest button
            fitter.horizontalFit = fitter.verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
            UiLayout.Min(column.gameObject, 420f);
            UnityEngine.UI.Button start = UiKit.Button(column, "StartButton", "menu.start");
            UnityEngine.UI.Button resume = UiKit.Button(column, "ContinueButton", "menu.continue");
            UnityEngine.UI.Button settingsButton = UiKit.Button(column, "SettingsButton", "menu.settings");
            UnityEngine.UI.Button quit = UiKit.Button(column, "QuitButton", "menu.quit");

            UiLayout.Apply(column);

            TextMeshProUGUI footer = UiKit.LocalText(background.transform, "Footer", "menu.footer", 22f,
                new Color(UiKit.Paper.r, UiKit.Paper.g, UiKit.Paper.b, 0.6f));
            UiKit.Place(footer.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1000f, 40f));

            SettingsMenuView settings = SettingsMenuBuilder.Build(canvas.transform, volume, eventSystem, null, UiKit.Night);
            DifficultyMenuView difficulty = DifficultyMenuBuilder.Build(canvas.transform, eventSystem, UiKit.Night);

            var view = background.gameObject.AddComponent<MainMenuView>();
            GameUiSetupTool.WirePanel(view, new MenuBuilder.Panel(background.gameObject, group,
                new[] { start, resume, settingsButton, quit }), eventSystem);
            EditorAssetUtils.Wire(view, ("startButton", start), ("continueButton", resume), ("quitButton", quit),
                ("settingsButton", settingsButton), ("settings", settings), ("difficultyMenu", difficulty));
        }
    }
}
