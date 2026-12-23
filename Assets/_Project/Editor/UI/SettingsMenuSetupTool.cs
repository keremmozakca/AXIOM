// Edit-mode tool. Menu: AXIOM/Setup/12. Add Settings Menu (Academy + Main Menu).
// For scenes built before the settings menu existed:
//   Academy:   rebuilds UI/Menu_Canvas/PauseMenu (Resume, Settings, Controls, Restart, Main Menu), the SettingsMenu
//              panel (volumes, look sensitivity, invert Y, quality, difficulty, language), the ControlsMenu page and
//              the Game Over menu. The HUD is left alone. The player's camera and the scene's VolumeStartup get PlayerOptions.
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

            foreach (string old in new[] { "PauseMenu", "SettingsMenu", "ControlsMenu", "GameOverMenu" })
            {
                Transform panel = menus.Find(old);
                if (panel != null) Object.DestroyImmediate(panel.gameObject);
            }
            var eventSystem = UiKit.EventSystem(AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath));
            SetUpQualityLevels();
            GameUiSetupTool.BuildPauseAndSettings(menus, gameState, eventSystem);
            Transform health = menus.parent.Find("HUD_Canvas/HealthBar/Label"); // the HUD is kept, its label gets its text key
            if (health != null) UiKit.Localized(health.GetComponent<TMPro.TMP_Text>(), "hud.health");
            WireOptions();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            MainMenuSetupTool.Run(rebuild: true); // saves MainMenu.unity and reopens the Academy
            Debug.Log("[AXIOM] Settings (volumes, look, invert Y, quality) and Controls page added; main menu rebuilt.");
        }

        // The URP template's "Mobile" level was excluded from desktop builds, so the Quality button had nothing to
        // switch to. Both levels are allowed on every platform and named for the player: 0 Low (the lighter URP
        // asset), 1 High (the full one, still the default).
        public static void SetUpQualityLevels()
        {
            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0];
            var so = new SerializedObject(asset);
            SerializedProperty levels = so.FindProperty("m_QualitySettings");
            string[] names = { "Low", "High" };
            for (int i = 0; i < levels.arraySize && i < names.Length; i++)
            {
                SerializedProperty level = levels.GetArrayElementAtIndex(i);
                level.FindPropertyRelative("name").stringValue = names[i];
                level.FindPropertyRelative("excludedTargetPlatforms").ClearArray();
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        // The camera reads the look options; VolumeStartup loads them when a scene starts (both scenes).
        public static void WireOptions()
        {
            var options = SettingsMenuBuilder.LoadOrCreateOptions();
            var look = Object.FindFirstObjectByType<Axiom.Player.PlayerCameraLook>(FindObjectsInactive.Include);
            if (look != null) EditorAssetUtils.Wire(look, ("options", options));
            foreach (var startup in Object.FindObjectsByType<Axiom.Audio.VolumeStartup>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                EditorAssetUtils.Wire(startup, ("options", options));
        }
    }
}
