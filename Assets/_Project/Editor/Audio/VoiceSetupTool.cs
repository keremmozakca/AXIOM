// Edit-mode tool for everything that is spoken. Menu: AXIOM/Setup/25. Add Voices (Academy). The guards are made here, the story's
// lines (film, lecture, meeting, notes, loudspeaker) by StoryVoiceBuilder.
// The recordings (Audio/Voice/Guards/VO_<key>_<speaker>.wav) were made with Piper TTS, voice en_GB-vctk-medium
// (CC BY 4.0), VCTK speakers p226 (95), p232 (60) and p254 (76); see docs/DEVLOG.md for the command. The German ones
// (Guards/DE/VO_<text key>_<speaker>.wav, voice de_DE-mls-medium, CC BY 4.0) come from Tools/Audio/make_voices.py DE.
//   1. Data/Audio/GuardVoiceSet: each bark key of the guard AI -> its three recordings per language.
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
        private static readonly int[] Speakers = { 95, 60, 76 }, GermanSpeakers = { 95, 20, 81 };

        // Name of the recording -> the text key GuardBrain.Bark raises (the states' Enter methods). 
        private static readonly (string file, string key)[] Lines =
        {
            ("Suspicious", "guard.suspicious"), ("Investigate", "guard.investigate"),
            ("Chase", "guard.chase"), ("Alarm", "guard.alarm"),
            ("Attack", "guard.attack"), ("Stunned", "guard.stunned"), ("KnockedOut", "guard.knocked_out"),
            ("Search", "guard.search"), ("Sleep", "guard.sleep"), ("Obey", "guard.obey"),
            ("Wake", "guard.wake"),
        };

        [MenuItem("AXIOM/Setup/25. Add Voices (Academy)")]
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
                EditorAssetUtils.Wire(voice, ("brain", guards[i]), ("voices", set), ("source", source), ("language", StoryVoiceBuilder.Settings()));
                bool officer = guards[i].name == GuardSetupTool.MeetingOfficerName; // his lines in the meeting are spoken by the second speaker
                EditorAssetUtils.SetInt(voice, "voice", officer ? 1 : i % Speakers.Length);
            }

            int story = StoryVoiceBuilder.Build();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] Guard voices added: {Lines.Length} lines x {Speakers.Length} voices, {guards.Length} guards speak. Story lines: {story}.");
        }

        private static AudioClip Recording(string path)
        {
            StoryVoiceBuilder.Import(path);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        private static GuardVoiceSet BuildSet()
        {
            var set = EditorAssetUtils.LoadOrCreate<GuardVoiceSet>(SetPath);
            set.voiceCount = Speakers.Length;
            set.lines = new GuardVoiceSet.Line[Lines.Length];
            for (int i = 0; i < Lines.Length; i++)
            {
                AudioClip[] clips = new AudioClip[Speakers.Length], german = new AudioClip[Speakers.Length];
                for (int v = 0; v < Speakers.Length; v++)
                {
                    clips[v] = Recording($"{Folder}VO_{Lines[i].file}_{Speakers[v]}.wav");
                    german[v] = Recording($"{Folder}DE/VO_{Lines[i].key}_{GermanSpeakers[v]}.wav");
                    if (german[v] == null) Debug.LogWarning($"[AXIOM] No German recording of {Lines[i].key} by speaker {GermanSpeakers[v]}.");
                    if (clips[v] != null) continue;
                    Debug.LogError($"[AXIOM] Missing voice line {Folder}VO_{Lines[i].file}_{Speakers[v]}.wav");
                    return null;
                }
                set.lines[i] = new GuardVoiceSet.Line { key = Lines[i].key, voices = clips, german = System.Array.Exists(german, c => c == null) ? null : german };
            }
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
            return set;
        }
    }
}
