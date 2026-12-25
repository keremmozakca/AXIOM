// The spoken story lines (P1), part of setup step 25. The recordings come from Tools/Audio/make_voices.py.
//   1. Data/Audio/VoiceLibrary: Audio/Voice/Lines/EN/VO_<key>.wav (and DE, when it exists) -> the key of the text.
//   2. "Voices/StoryVoice": one AudioSource with LineVoice, listening to the dialogue boxes and to the notes.
//   3. "Voices/Loudspeaker": Kessler's announcements after four objectives.
//   4. The meeting's lines are shown at least as long as they are spoken. A Timeline line that is shorter than its recording
//      (in either language) is reported: its times belong to OpeningScript, ClosingScript or PrologueTimelineBuilder.
// Run after steps 23 and 32, which make the dialogue boxes and the actors.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Axiom.Audio;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Story;
using Axiom.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.Timeline;

namespace Axiom.EditorTools
{
    public static class StoryVoiceBuilder
    {
        private const string Lines = "Assets/_Project/Audio/Voice/Lines/", LibraryPath = "Assets/_Project/Data/Audio/VoiceLibrary.asset";
        private const float Rest = 0.4f; // seconds a line stays after its last word

        // The objective that has just been done -> what Kessler says about it.
        private static readonly (string objective, string key)[] Announcements =
        {
            ("03_EnterCourtyard", "announce.curfew"), ("05_EnterLibrary", "announce.lenz"),
            ("13_OverloadCapacitor", "announce.sabotage"), ("17_BroadcastManifesto", "announce.transmitter"),
        };

        public static AudioClip English(string key) => Recording("EN", key);

        public static AudioClip Recording(string language, string key) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{Lines}{language}/VO_{key}.wav");

        // Seconds of the longer recording; 0 for a line without a voice. The times on the screen are the same in both languages.
        public static float Longest(string key)
        {
            AudioClip english = English(key), german = Recording("DE", key);
            return Mathf.Max(english != null ? english.length : 0f, german != null ? german.length : 0f);
        }

        public static int Build()
        {
            VoiceLibrary library = BuildLibrary();
            Transform root = EditorAssetUtils.FindOrCreateRoot("Voices").transform;
            DialogueBoxView[] boxes = Object.FindObjectsByType<DialogueBoxView>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            DialogueBoxView dialogue = boxes.First(b => b.name == "DialogueBox"), thoughts = boxes.First(b => b.name == "Thoughts"),
                manifesto = boxes.First(b => b.name == "Manifesto");

            GameObject mouth = EditorAssetUtils.FindOrCreateChild(root, "StoryVoice").gameObject;
            var source = EditorAssetUtils.GetOrAdd<AudioSource>(mouth);
            source.playOnAwake = false;
            source.outputAudioMixerGroup = AudioMixerBuilder.Group(AudioMixerBuilder.LoadOrCreateMixer(), "Voice");
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            source.minDistance = 9f; // the lecture hall: understood from the last row
            source.maxDistance = 45f;
            source.dopplerLevel = 0f;
            source.priority = 0; // never dropped for footsteps
            var voice = EditorAssetUtils.GetOrAdd<LineVoice>(mouth);
            EditorAssetUtils.Wire(voice, ("library", library), ("source", source), ("language", Settings()), ("music", Object.FindFirstObjectByType<MusicLayerController>()),
                ("gameState", Object.FindFirstObjectByType<GameStateManager>()), ("note", Object.FindFirstObjectByType<NoteView>(FindObjectsInactive.Include)));
            EditorAssetUtils.WireArray(voice, "boxes", new Object[] { dialogue, thoughts, manifesto });
            WireSpeakers(voice);

            var announcer = EditorAssetUtils.GetOrAdd<LoudspeakerAnnouncer>(EditorAssetUtils.FindOrCreateChild(root, "Loudspeaker").gameObject);
            EditorAssetUtils.Wire(announcer, ("objectives", Object.FindFirstObjectByType<ObjectiveManager>()), ("view", dialogue));
            WireAnnouncements(announcer);

            foreach (var talk in Object.FindObjectsByType<OverheardConversation>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                FitToRecordings(new SerializedObject(talk), "lines");
            ReportShortLines("Prologue");
            ReportShortLines("Opening");
            ReportShortLines("Closing");
            return library.lines.Length;
        }

        internal static LanguageSettings Settings() =>
            AssetDatabase.LoadAssetAtPath<LanguageSettings>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("t:LanguageSettings")[0]));

        private static VoiceLibrary BuildLibrary()
        {
            var library = EditorAssetUtils.LoadOrCreate<VoiceLibrary>(LibraryPath);
            var lines = new List<VoiceLibrary.Line>();
            foreach (string file in Directory.GetFiles(Lines + "EN", "VO_*.wav").OrderBy(f => f))
            {
                string key = Path.GetFileNameWithoutExtension(file).Substring(3);
                Import($"{Lines}EN/VO_{key}.wav");
                Import($"{Lines}DE/VO_{key}.wav");
                lines.Add(new VoiceLibrary.Line { key = key, english = English(key), german = Recording("DE", key) });
            }
            library.lines = lines.ToArray();
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            return library;
        }

        // Speech is long and played once: compressed in memory, loaded with the scene, so that no shout waits for the disk.
        internal static void Import(string path)
        {
            if (!(AssetImporter.GetAtPath(path) is AudioImporter importer)) return;
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            if (settings.loadType == AudioClipLoadType.CompressedInMemory && importer.forceToMono) return;
            settings.loadType = AudioClipLoadType.CompressedInMemory;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.75f;
            settings.preloadAudioData = true;
            importer.defaultSampleSettings = settings;
            importer.forceToMono = true;
            importer.SaveAndReimport();
        }

        private static void WireSpeakers(LineVoice voice)
        {
            Transform npcs = EditorAssetUtils.FindOrCreateRoot("NPCs").transform, prologue = EditorAssetUtils.FindOrCreateRoot("Prologue").transform;
            (string key, Transform person)[] people =
            {
                ("speaker.lenz", prologue.Find("Lenz")), ("speaker.kessler", prologue.Find("Kessler")),
                ("speaker.officer", npcs.Find(GuardSetupTool.MeetingOfficerName)),
                ("speaker.hale", npcs.Find("Civilians/Prof_Hale")), ("speaker.marsh", npcs.Find("Civilians/Prof_Marsh")),
            };
            var so = new SerializedObject(voice);
            SerializedProperty array = so.FindProperty("speakers");
            array.arraySize = people.Length;
            for (int i = 0; i < people.Length; i++)
            {
                if (people[i].person == null) Debug.LogWarning($"[AXIOM] Nobody in the scene for {people[i].key}: this voice has no place.");
                array.GetArrayElementAtIndex(i).FindPropertyRelative("speakerKey").stringValue = people[i].key;
                array.GetArrayElementAtIndex(i).FindPropertyRelative("person").objectReferenceValue = people[i].person;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireAnnouncements(LoudspeakerAnnouncer announcer)
        {
            var so = new SerializedObject(announcer);
            SerializedProperty array = so.FindProperty("announcements");
            array.arraySize = Announcements.Length;
            for (int i = 0; i < Announcements.Length; i++)
            {
                SerializedProperty entry = array.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("after").objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<ObjectiveData>($"Assets/_Project/Data/Objectives/{Announcements[i].objective}.asset");
                entry.FindPropertyRelative("lineKey").stringValue = Announcements[i].key;
                entry.FindPropertyRelative("seconds").floatValue = 1f;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            FitToRecordings(so, "announcements", 4f);
        }

        private static void FitToRecordings(SerializedObject so, string field, float atLeast = 0f)
        {
            so.Update();
            SerializedProperty array = so.FindProperty(field);
            for (int i = 0; i < array.arraySize; i++)
            {
                SerializedProperty entry = array.GetArrayElementAtIndex(i), seconds = entry.FindPropertyRelative("seconds");
                float spoken = Longest(entry.FindPropertyRelative("lineKey").stringValue);
                seconds.floatValue = Mathf.Max(atLeast, seconds.floatValue, spoken > 0f ? spoken + Rest : 0f);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ReportShortLines(string timelineName)
        {
            var timeline = AssetDatabase.LoadAssetAtPath<TimelineAsset>($"Assets/_Project/Data/Story/{timelineName}.playable");
            foreach (TimelineClip shown in timeline.GetOutputTracks().OfType<DialogueTrack>().SelectMany(t => t.GetClips()))
            {
                float spoken = Longest(((DialogueClip)shown.asset).lineKey);
                if (spoken > shown.duration + 0.05)
                    Debug.LogWarning($"[AXIOM] {shown.displayName} is shown for {shown.duration:0.0} s, but its recording lasts {spoken:0.0} s.");
            }
        }
    }
}
