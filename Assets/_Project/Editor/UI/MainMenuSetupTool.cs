// Edit-mode tool. Menu: AXIOM/Setup/6. Build Main Menu Scene.
// Opens MainMenu.unity and builds: a night-blue background, the title, and Start / Continue / Quit buttons
// driven by MainMenuView. Saves the scene and returns to Academy.unity.
// The canvas is built only if it is missing (delete "MainMenu_Canvas" to rebuild it).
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
        public static void Run()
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
            bool exists = false;
            foreach (GameObject root in scene.GetRootGameObjects()) exists |= root.name == "MainMenu_Canvas";
            if (!exists) BuildMenu(eventSystem);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            Debug.Log("[AXIOM] Main menu scene built.");
        }

        private static void BuildMenu(EventSystem eventSystem)
        {
            Canvas canvas = UiKit.ScreenCanvas(null, "MainMenu_Canvas", 0);

            UnityEngine.UI.Image background = UiKit.Image(canvas.transform, "MainMenu", UiKit.Night, raycastTarget: true);
            UiKit.Stretch(background.rectTransform);
            var group = background.gameObject.AddComponent<CanvasGroup>();

            TextMeshProUGUI title = UiKit.Text(background.transform, "Title", "AXIOM", 150f, UiKit.Gold, style: FontStyles.Bold);
            UiKit.Place(title.rectTransform, new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200f, 180f));
            TextMeshProUGUI subtitle = UiKit.Text(background.transform, "Subtitle", "Theorem of Rebellion", 44f, UiKit.Paper,
                style: FontStyles.Italic);
            UiKit.Place(subtitle.rectTransform, new Vector2(0.5f, 0.6f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200f, 70f));

            RectTransform column = UiKit.ButtonColumn(background.transform, "Buttons", 18f);
            UiKit.Place(column, new Vector2(0.5f, 0.48f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(420f, 3 * 64f + 2 * 18f));
            UnityEngine.UI.Button start = UiKit.Button(column, "StartButton", "Start");
            UnityEngine.UI.Button resume = UiKit.Button(column, "ContinueButton", "Continue");
            UnityEngine.UI.Button quit = UiKit.Button(column, "QuitButton", "Quit");

            TextMeshProUGUI footer = UiKit.Text(background.transform, "Footer", "CSE 4213 Game Programming · 3D Track", 22f,
                new Color(UiKit.Paper.r, UiKit.Paper.g, UiKit.Paper.b, 0.6f));
            UiKit.Place(footer.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1000f, 40f));

            var view = background.gameObject.AddComponent<MainMenuView>();
            GameUiSetupTool.WirePanel(view, new MenuBuilder.Panel(background.gameObject, group, new[] { start, resume, quit }), eventSystem);
            EditorAssetUtils.Wire(view, ("startButton", start), ("continueButton", resume), ("quitButton", quit));
        }
    }
}
