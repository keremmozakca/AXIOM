// Edit-mode tool that prepares the project skeleton described in docs/GDD.md:
// the Assets/_Project folder tree, the physics layers, the two game scenes and the build scene list.
// Safe to run more than once: existing folders, layers and scenes are left as they are.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class ProjectSetupTool
    {
        private const string Root = "Assets/_Project";
        private const string MainMenuScenePath = Root + "/Scenes/MainMenu.unity";
        private const string AcademyScenePath = Root + "/Scenes/Academy.unity";
        private const string InputActionsOldPath = "Assets/InputSystem_Actions.inputactions";
        private const string InputActionsNewPath = Root + "/Data/Input/InputSystem_Actions.inputactions";

        // Folder tree from the "Klasör yapısı" section of the GDD (paths relative to Assets/_Project).
        private static readonly string[] Folders =
        {
            "Art/Models", "Art/Materials", "Art/Textures", "Art/Animations", "Art/VFX", "Art/UI",
            "Audio/Music", "Audio/SFX", "Audio/Mixer",
            "Data/Guards", "Data/Civilians", "Data/Gadgets", "Data/Player", "Data/Events", "Data/Input",
            "Prefabs/Characters", "Prefabs/Gadgets", "Prefabs/Environment", "Prefabs/Interactables", "Prefabs/UI",
            "Scenes",
            "Scripts/Core", "Scripts/Player", "Scripts/Gadgets",
            "Scripts/AI/Common", "Scripts/AI/Guard", "Scripts/AI/Civilian",
            "Scripts/World", "Scripts/UI", "Scripts/Audio",
            "Editor",
        };

        // User layers start at index 8 so the built-in layers (0-7) stay untouched.
        private static readonly string[] Layers =
        {
            "Player", "NPC", "Environment", "Interactable", "Throwable", "VisionBlocker", "Unconscious",
        };
        private const int FirstUserLayer = 8;

        [MenuItem("AXIOM/Setup/1. Run Full Project Setup")]
        public static void RunAll()
        {
            CreateFolders();
            MoveInputActions();
            DefineLayers();
            CreateScenes();
            Debug.Log("[AXIOM] Project setup finished.");
        }

        // Entry point for: Unity -batchmode -quit -executeMethod Axiom.EditorTools.ProjectSetupTool.RunFromCommandLine
        public static void RunFromCommandLine() => RunAll();

        [MenuItem("AXIOM/Setup/Create Folders")]
        public static void CreateFolders()
        {
            foreach (string relative in Folders)
            {
                string current = Root;
                EnsureFolder("Assets", "_Project");
                foreach (string part in relative.Split('/'))
                {
                    EnsureFolder(current, part);
                    current = current + "/" + part;
                }

                // Git does not track empty folders. A hidden .gitkeep (ignored by Unity) keeps them in the repo.
                string keep = Path.Combine(current, ".gitkeep");
                if (!File.Exists(keep)) File.WriteAllText(keep, string.Empty);
            }
            AssetDatabase.Refresh();
        }

        private static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name))
                AssetDatabase.CreateFolder(parent, name);
        }

        // Moves the project-wide Input Actions asset into _Project. The GUID is kept, so the
        // project-wide actions setting and every InputActionReference stay valid.
        private static void MoveInputActions()
        {
            if (AssetDatabase.LoadMainAssetAtPath(InputActionsOldPath) == null) return;
            string error = AssetDatabase.MoveAsset(InputActionsOldPath, InputActionsNewPath);
            if (!string.IsNullOrEmpty(error)) Debug.LogError("[AXIOM] Could not move input actions: " + error);
        }

        [MenuItem("AXIOM/Setup/Define Layers")]
        public static void DefineLayers()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");

            for (int i = 0; i < Layers.Length; i++)
            {
                SerializedProperty slot = layers.GetArrayElementAtIndex(FirstUserLayer + i);
                if (slot.stringValue == Layers[i]) continue;
                if (!string.IsNullOrEmpty(slot.stringValue))
                {
                    Debug.LogWarning($"[AXIOM] Layer {FirstUserLayer + i} is already '{slot.stringValue}', skipped.");
                    continue;
                }
                slot.stringValue = Layers[i];
            }
            tagManager.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        [MenuItem("AXIOM/Setup/Create Scenes")]
        public static void CreateScenes()
        {
            CreateSceneIfMissing(MainMenuScenePath, NewSceneSetup.DefaultGameObjects);
            CreateSceneIfMissing(AcademyScenePath, NewSceneSetup.EmptyScene);

            var buildScenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(AcademyScenePath, true),
            };
            EditorBuildSettings.scenes = buildScenes.ToArray();
        }

        private static void CreateSceneIfMissing(string path, NewSceneSetup setup)
        {
            if (File.Exists(path)) return;
            var scene = EditorSceneManager.NewScene(setup, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, path);
        }
    }
}
