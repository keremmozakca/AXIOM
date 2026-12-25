// Edit-mode tool. Menu: AXIOM/Setup/11. Add Sound Effects (Academy).
//   1. SoundLibraryBuilder: import options and the SoundSet assets. AudioMixerBuilder: the mixer
//      (Master > Music, SFX, Voice) and the VolumeSettings asset.
//   2. Scene "Audio" root: OneShotPool (12 pre-placed 3D AudioSources), NoiseSoundPlayer (one line per noise
//      type: footsteps, landing, resonator, glass, gunshot, takedown), PlayerHurtSound and VolumeStartup.
//      Every source plays through the mixer's SFX group.
//   3. Runs "4. Place Guards": the guard prefab gets NpcFootsteps with its own 3D AudioSource.
// Saves Academy.unity. Safe to run again.
using Axiom.Audio;
using Axiom.Core.Events;
using Axiom.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;

namespace Axiom.EditorTools
{
    public static class AudioSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string NoiseChannelPath = "Assets/_Project/Data/Events/NoiseChannel.asset";
        private const string NoiseSettingsPath = "Assets/_Project/Data/Player/NoiseSettings.asset";
        private const int PoolSize = 12;

        [MenuItem("AXIOM/Setup/11. Add Sound Effects (Academy)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }

            var noiseChannel = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>(NoiseChannelPath);
            var noiseSettings = AssetDatabase.LoadAssetAtPath<NoiseSettings>(NoiseSettingsPath);
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            if (noiseChannel == null || noiseSettings == null || !player.TryGetComponent(out PlayerHealth health))
            {
                Debug.LogError("[AXIOM] NoiseChannel, NoiseSettings or the player's health missing. Run steps 2 and 4 first.");
                return;
            }

            AudioMixer mixer = AudioMixerBuilder.LoadOrCreateMixer();
            if (mixer == null) return;
            VolumeSettings volume = AudioMixerBuilder.LoadOrCreateVolumeSettings(mixer);
            SoundLibraryBuilder.Library sounds = SoundLibraryBuilder.Build();
            GameObject audioRoot = EditorAssetUtils.FindOrCreateRoot("Audio");
            AudioOneShotPool pool = BuildPool(audioRoot.transform, AudioMixerBuilder.Group(mixer, "SFX"));
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<VolumeStartup>(audioRoot), ("settings", volume));

            var noisePlayer = EditorAssetUtils.GetOrAdd<NoiseSoundPlayer>(audioRoot);
            EditorAssetUtils.Wire(noisePlayer, ("noiseChannel", noiseChannel), ("pool", pool));
            WireNoiseSounds(noisePlayer, sounds);

            var hurt = EditorAssetUtils.GetOrAdd<PlayerHurtSound>(audioRoot);
            EditorAssetUtils.Wire(hurt, ("health", health), ("pool", pool), ("hurt", sounds.PlayerHurt));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            GuardSetupTool.Run(); // rebuilds the guard prefab with NpcFootsteps and saves the scene
            Debug.Log("[AXIOM] Sound effects added: sound sets, one-shot pool, noise sounds and guard footsteps.");
        }

        private static AudioOneShotPool BuildPool(Transform audioRoot, AudioMixerGroup output)
        {
            Transform poolRoot = EditorAssetUtils.FindOrCreateChild(audioRoot, "OneShotPool");
            for (int i = poolRoot.childCount - 1; i >= 0; i--) Object.DestroyImmediate(poolRoot.GetChild(i).gameObject);

            var sources = new AudioSource[PoolSize];
            for (int i = 0; i < PoolSize; i++)
            {
                Transform child = EditorAssetUtils.FindOrCreateChild(poolRoot, $"OneShot_{i:00}");
                sources[i] = Configure3D(child.gameObject.AddComponent<AudioSource>(), output);
            }

            var pool = EditorAssetUtils.GetOrAdd<AudioOneShotPool>(poolRoot.gameObject);
            var so = new SerializedObject(pool);
            SerializedProperty list = so.FindProperty("sources");
            list.arraySize = sources.Length;
            for (int i = 0; i < sources.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = sources[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return pool;
        }

        // Shared by the pool and the guard's footstep source: fully 3D, natural (logarithmic) fade, no Doppler,
        // played through a mixer group (SFX) so the settings slider controls it.
        public static AudioSource Configure3D(AudioSource source, AudioMixerGroup output)
        {
            source.outputAudioMixerGroup = output;
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            source.dopplerLevel = 0f;
            return source;
        }

        // Which sound belongs to which noise. Also called by step 31, which adds the noise of a dragged body.
        internal static void WireNoiseSounds(NoiseSoundPlayer player, SoundLibraryBuilder.Library sounds)
        {
            var noiseSettings = AssetDatabase.LoadAssetAtPath<NoiseSettings>(NoiseSettingsPath);
            SetNoiseSounds(player,
                (NoiseType.Footstep, sounds.PlayerFootstep, noiseSettings.sprintRadius),
                (NoiseType.Landing, sounds.Landing, noiseSettings.landingRadius),
                (NoiseType.Resonator, sounds.Resonator, 0f),
                (NoiseType.Glass, sounds.Glass, 0f),
                (NoiseType.Gunshot, sounds.Gunshot, 0f),
                (NoiseType.Takedown, sounds.TakedownPunch, 0f),
                (NoiseType.Takedown, sounds.TakedownBody, 0f),
                (NoiseType.Drag, sounds.Drag, 0f));
        }

        private static void SetNoiseSounds(NoiseSoundPlayer player, params (NoiseType type, SoundSet sound, float reference)[] entries)
        {
            var so = new SerializedObject(player);
            SerializedProperty list = so.FindProperty("sounds");
            list.arraySize = entries.Length;
            for (int i = 0; i < entries.Length; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("type").enumValueIndex = (int)entries[i].type;
                element.FindPropertyRelative("sound").objectReferenceValue = entries[i].sound;
                element.FindPropertyRelative("referenceRadius").floatValue = entries[i].reference;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
