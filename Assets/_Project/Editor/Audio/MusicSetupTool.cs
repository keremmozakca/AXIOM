// Edit-mode tool. Menu: AXIOM/Setup/13. Add Music (Academy + Main Menu).
//   1. Music clips (Audio/Music): streamed from disk (long files, little memory), Vorbis.
//   2. Academy: AlertLevelManager on "Systems", listening to every guard under "NPCs";
//      "Audio/Music" with three looping 2D sources (Calm, Tense, Alarm) and MusicLayerController.
//   3. Main menu: "Audio/Music" with the Calm track alone.
// Every music source plays through the mixer's Music group. Saves both scenes and ends in Academy.unity.
// Run it again after adding guards, so the AlertLevelManager knows all of them.
using Axiom.AI;
using Axiom.AI.Guard;
using Axiom.Audio;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;

namespace Axiom.EditorTools
{
    public static class MusicSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string MusicFolder = "Assets/_Project/Audio/Music";
        private static readonly string[] LayerFiles =
        {
            MusicFolder + "/KevinMacLeod_LongNoteOne.mp3",  // Calm
            MusicFolder + "/KevinMacLeod_GloomHorizon.mp3", // Tense
            MusicFolder + "/KevinMacLeod_EvilMarch.mp3",    // Alarm
        };
        private static readonly string[] LayerNames = { "Music_Calm", "Music_Tense", "Music_Alarm" };

        [MenuItem("AXIOM/Setup/13. Add Music (Academy + Main Menu)")]
        public static void Run()
        {
            AudioClip[] clips = LoadClips();
            AudioMixer mixer = AudioMixerBuilder.LoadOrCreateMixer();
            if (clips == null || mixer == null) return;
            AudioMixerGroup musicGroup = AudioMixerBuilder.Group(mixer, "Music");

            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            GuardBrain[] guards = EditorAssetUtils.FindOrCreateRoot("NPCs").GetComponentsInChildren<GuardBrain>(true);
            var alertLevel = EditorAssetUtils.GetOrAdd<AlertLevelManager>(EditorAssetUtils.FindOrCreateRoot("Systems"));
            var so = new SerializedObject(alertLevel);
            SerializedProperty list = so.FindProperty("guards");
            list.arraySize = guards.Length;
            for (int i = 0; i < guards.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = guards[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            BuildPlayer(clips, LayerNames, musicGroup, alertLevel);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            BuildPlayer(new[] { clips[0] }, new[] { "Music_Menu" }, musicGroup, null);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            Debug.Log($"[AXIOM] Music added: 3 layers following {guards.Length} guards, menu music in the main menu.");
        }

        // "Audio/Music": one child AudioSource per clip, wired to a MusicLayerController in the same order.
        private static void BuildPlayer(AudioClip[] clips, string[] names, AudioMixerGroup output, AlertLevelManager alertLevel)
        {
            Transform music = EditorAssetUtils.FindOrCreateChild(EditorAssetUtils.FindOrCreateRoot("Audio").transform, "Music");
            for (int i = music.childCount - 1; i >= 0; i--) Object.DestroyImmediate(music.GetChild(i).gameObject);

            var sources = new AudioSource[clips.Length];
            for (int i = 0; i < clips.Length; i++)
            {
                AudioSource source = EditorAssetUtils.FindOrCreateChild(music, names[i]).gameObject.AddComponent<AudioSource>();
                source.clip = clips[i];
                source.outputAudioMixerGroup = output;
                source.loop = true;
                source.playOnAwake = false; // MusicLayerController starts all layers together
                source.spatialBlend = 0f;   // 2D: music is not placed in the world
                source.volume = 0f;
                sources[i] = source;
            }

            var controller = EditorAssetUtils.GetOrAdd<MusicLayerController>(music.gameObject);
            EditorAssetUtils.Wire(controller, ("alertLevel", alertLevel));
            var so = new SerializedObject(controller);
            SerializedProperty list = so.FindProperty("layers");
            list.arraySize = sources.Length;
            for (int i = 0; i < sources.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = sources[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Long tracks: streamed instead of loaded whole into memory, imported in the background.
        private static AudioClip[] LoadClips()
        {
            var clips = new AudioClip[LayerFiles.Length];
            for (int i = 0; i < LayerFiles.Length; i++)
            {
                if (AssetImporter.GetAtPath(LayerFiles[i]) is not AudioImporter importer)
                {
                    Debug.LogError("[AXIOM] Music file missing: " + LayerFiles[i]);
                    return null;
                }
                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                if (settings.loadType != AudioClipLoadType.Streaming)
                {
                    settings.loadType = AudioClipLoadType.Streaming;
                    settings.compressionFormat = AudioCompressionFormat.Vorbis;
                    settings.quality = 0.5f;
                    importer.defaultSampleSettings = settings;
                    importer.loadInBackground = true;
                    importer.SaveAndReimport();
                }
                clips[i] = AssetDatabase.LoadAssetAtPath<AudioClip>(LayerFiles[i]);
            }
            return clips;
        }
    }
}
