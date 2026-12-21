// Edit-mode tool for the guards' spoken lines (Faz 4). Menu: AXIOM/Setup/25. Add Guard Voices (Academy).
// The recordings (Audio/Voice/Guards/VO_<key>_<speaker>.wav) were made with Piper TTS, voice en_GB-vctk-medium
// (CC BY 4.0), VCTK speakers p226 (95), p232 (60) and p254 (76); see docs/DEVLOG.md for the command.
//   1. Data/Audio/GuardVoiceSet: each bark text of the guard AI -> its three recordings.
//   2. Every guard: a 3D AudioSource on the Voice mixer group and a GuardVoice with voice 0, 1, 2 in turn.
// Run after step 4 (step 15 runs it at the end). Saves Academy.unity. Safe to run again.
using Axiom.AI.Guard;
using Axiom.Audio;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class VoiceSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string Folder = "Assets/_Project/Audio/Voice/Guards/";
        private const string SetPath = "Assets/_Project/Data/Audio/GuardVoiceSet.asset";
        private static readonly int[] Speakers = { 95, 60, 76 };

        // File key -> the exact text GuardBrain.Bark says (the states' Enter methods).
        private static readonly (string key, string text)[] Lines =
        {
            ("Suspicious", "Who's there?"), ("Investigate", "I'd better check that."),
            ("Chase", "Intruder! Stop right there!"), ("Alarm", "Man down! Intruder in the Academy!"),
            ("Attack", "Take that!"), ("Stunned", "Argh!"), ("KnockedOut", "Ugh..."),
            ("Search", "Where did they go?"), ("Sleep", "...so tired..."), ("Obey", "Yes... at once."),
        };

        [MenuItem("AXIOM/Setup/25. Add Guard Voices (Academy)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            GuardVoiceSet set = BuildSet();
            if (set == null) return;
            var voiceGroup = AudioMixerBuilder.Group(AudioMixerBuilder.LoadOrCreateMixer(), "Voice");

            GuardBrain[] guards = EditorAssetUtils.FindOrCreateRoot("NPCs").GetComponentsInChildren<GuardBrain>(true);
            for (int i = 0; i < guards.Length; i++)
            {
                Transform mouth = EditorAssetUtils.FindOrCreateChild(guards[i].transform, "Voice");
                mouth.localPosition = new Vector3(0f, 1.65f, 0.1f);
                AudioSource source = AudioSetupTool.Configure3D(EditorAssetUtils.GetOrAdd<AudioSource>(mouth.gameObject), voiceGroup);
                source.minDistance = 2f;
                source.maxDistance = 22f;
                source.pitch = 0.94f; // a little deeper than the raw voice
                var voice = EditorAssetUtils.GetOrAdd<GuardVoice>(guards[i].gameObject);
                EditorAssetUtils.Wire(voice, ("brain", guards[i]), ("voices", set), ("source", source));
                EditorAssetUtils.SetInt(voice, "voice", i % Speakers.Length);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] Guard voices added: {Lines.Length} lines x {Speakers.Length} voices, {guards.Length} guards speak.");
        }

        private static GuardVoiceSet BuildSet()
        {
            var set = EditorAssetUtils.LoadOrCreate<GuardVoiceSet>(SetPath);
            set.voiceCount = Speakers.Length;
            set.lines = new GuardVoiceSet.Line[Lines.Length];
            for (int i = 0; i < Lines.Length; i++)
            {
                var clips = new AudioClip[Speakers.Length];
                for (int v = 0; v < Speakers.Length; v++)
                {
                    clips[v] = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Folder}VO_{Lines[i].key}_{Speakers[v]}.wav");
                    if (clips[v] != null) continue;
                    Debug.LogError($"[AXIOM] Missing voice line {Folder}VO_{Lines[i].key}_{Speakers[v]}.wav");
                    return null;
                }
                set.lines[i] = new GuardVoiceSet.Line { text = Lines[i].text, voices = clips };
            }
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
            return set;
        }
    }
}
