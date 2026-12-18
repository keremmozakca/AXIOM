// Edit-mode tool. Menu: AXIOM/Setup/12. Add Settings Menu (Academy + Main Menu).
// For scenes built before the settings menu existed:
//   Academy:   rebuilds UI/Menu_Canvas/PauseMenu with a Settings button and adds the SettingsMenu panel.
//              The HUD and Game Over menu are left alone.
//   Main menu: rebuilds MainMenu_Canvas (now with Settings) and adds the "Audio" object with VolumeStartup.
// Saves both scenes and ends in Academy.unity. Safe to run again.
using Axiom.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Axiom.EditorTools
{
    public static class SettingsMenuSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string InputActionsPath = "Assets/_Project/Data/Input/InputSystem_Actions.inputactions";

        [MenuItem("AXIOM/Setup/12. Add Settings Menu (Academy + Main Menu)")]
        public static void Run()
        {
            if (!UiKit.EnsureTmpEssentials()) return;
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }

            Transform menus = EditorAssetUtils.FindOrCreateRoot("UI").transform.Find("Menu_Canvas");
            if (menus == null || !EditorAssetUtils.FindOrCreateRoot("Systems").TryGetComponent(out GameStateManager gameState))
            {
                Debug.LogError("[AXIOM] UI/Menu_Canvas or the GameStateManager is missing. Run step 5 first.");
                return;
            }

            foreach (string old in new[] { "PauseMenu", "SettingsMenu" })
            {
                Transform panel = menus.Find(old);
                if (panel != null) Object.DestroyImmediate(panel.gameObject);
            }
            var eventSystem = UiKit.EventSystem(AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath));
            GameUiSetupTool.BuildPauseAndSettings(menus, gameState, eventSystem);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            MainMenuSetupTool.Run(rebuild: true); // saves MainMenu.unity and reopens the Academy
            Debug.Log("[AXIOM] Settings menu added to the pause menu and the main menu.");
        }
    }
}
