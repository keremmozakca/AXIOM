// VOICE CHECK — is every line of the story heard? Menu: AXIOM/Debug/Check Voices and Check Voices (German) (Play mode, Academy,
// while the film runs).
//   1. film and lecture: jumps to every line; a moment later its own recording must sound, from the speaker's mouth;
//   2. pause: the voice stands still and goes on afterwards; skip: it stops at once;
//   3. the meeting's lines come from their speakers, the three notes are read;
//   4. Kessler's announcements come after their objectives and are not cut off, and the music steps back under them;
//   5. every guard says each of his lines, and after a change of the language the next line is spoken in the other one.
using System.Linq;
using Axiom.AI.Guard;
using Axiom.Audio;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.EditorTools.Autoplay;
using Axiom.Story;
using Axiom.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.EditorTools
{
    public static class VoiceCheck
    {
        private static AudioSource source;
        private static readonly float[] Samples = new float[1024];

        private static string spoken; // folder of the recordings that must be heard: EN or DE

        [MenuItem("AXIOM/Debug/Check Voices", true), MenuItem("AXIOM/Debug/Check Voices (German)", true)]
        private static bool CanRun() => Application.isPlaying;

        [MenuItem("AXIOM/Debug/Check Voices")]
        private static void English() => Run(Language.English);

        [MenuItem("AXIOM/Debug/Check Voices (German)")]
        private static void German() => Run(Language.German);

        private static async void Run(Language tested)
        {
            Application.runInBackground = true;
            LanguageSettings settings = LocalizationSetupTool.LoadOrCreateSettings();
            Language chosen = settings.Current;
            var pad = new AutoplayPad();
            EditorApplication.update += pad.Send;
            try
            {
                pad.Stop();
                settings.Select(tested);
                spoken = tested == Language.German ? "DE" : "EN";
                source = Object.FindFirstObjectByType<LineVoice>().GetComponent<AudioSource>();
                var prologue = Object.FindFirstObjectByType<PrologueDirector>();
                if (!prologue.IsFilm)
                {
                    PlayCheck.Report("the film is running", false, "start a new game first");
                    return;
                }
                await EveryLine(GameObject.Find("Opening/Director").GetComponent<PlayableDirector>());
                pad.Tap(GamepadButton.South);
                await PlayCheck.Until(() => !prologue.IsFilm, 3f);
                var lecture = prologue.GetComponentInChildren<PlayableDirector>();
                await EveryLine(lecture);
                await Pause(pad);
                pad.Tap(GamepadButton.South);
                await PlayCheck.Until(() => !prologue.IsPlaying, 3f);
                await PlayCheck.Seconds(0.2f);
                PlayCheck.Report("skipping stops the voice", !prologue.IsPlaying && !source.isPlaying, "");

                DialogueBoxView box = Object.FindObjectsByType<DialogueBoxView>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(b => b.name == "DialogueBox");
                foreach ((string who, string key) in new[] { ("officer", "week"), ("hale", "burn"), ("officer", "hold"), ("marsh", "optics") })
                {
                    box.Show("speaker." + who, "meeting." + key);
                    await Heard("meeting." + key, who == "officer" ? "Guard_MeetingOfficer" : who == "hale" ? "Prof_Hale" : "Prof_Marsh");
                }
                box.Hide();
                var note = Object.FindFirstObjectByType<NoteView>(FindObjectsInactive.Include);
                foreach (string key in new[] { "note.helios", "note.lock", "note.overload" })
                {
                    note.Show("note.title", key);
                    await Heard(key, null);
                }
                await Guard(tested);
                settings.Select(tested == Language.German ? Language.English : Language.German);
                spoken = tested == Language.German ? "EN" : "DE";
                box.Show("speaker.lenz", "prologue.welcome");
                await Heard("prologue.welcome", null);
                settings.Select(tested);
                spoken = tested == Language.German ? "DE" : "EN";
                box.Hide();
                await Announcements(box);
            }
            finally
            {
                settings.Select(chosen);
                EditorApplication.update -= pad.Send;
                pad.Dispose();
                Debug.Log("[CHECK] end of report");
            }
        }

        private static async Awaitable EveryLine(PlayableDirector director)
        {
            var clips = ((TimelineAsset)director.playableAsset).GetOutputTracks().OfType<DialogueTrack>().SelectMany(t => t.GetClips()).OrderBy(c => c.start);
            foreach (TimelineClip clip in clips)
            {
                var line = (DialogueClip)clip.asset;
                if (StoryVoiceBuilder.English(line.lineKey) == null) continue; // name cards
                director.time = clip.start - 0.05; // from its first word, even if it is already on the screen
                await PlayCheck.Until(() => director.time > clip.start && source.isPlaying, 8f);
                string who = line.speakerKey == "speaker.lenz" ? "Lenz" : line.speakerKey == "speaker.kessler" ? "Kessler" : null;
                await Heard(line.lineKey, who);
            }
        }

        // The right recording plays, it is not silent, and it comes from the right head (null: from nowhere).
        private static async Awaitable Heard(string key, string person)
        {
            float loudest = 0f;
            bool right = false; // a short line may be over before the listening is
            for (float t = 0f; t < 0.7f; t += Time.unscaledDeltaTime)
            {
                await Awaitable.NextFrameAsync();
                right |= source.isPlaying && source.clip == StoryVoiceBuilder.Recording(spoken, key);
                source.GetOutputData(Samples, 0);
                loudest = Mathf.Max(loudest, Samples.Max(Mathf.Abs));
            }
            right &= source.clip == StoryVoiceBuilder.Recording(spoken, key);
            GameObject head = person != null ? GameObject.Find(person) : null;
            float away = head != null ? Vector3.Distance(source.transform.position, head.transform.position + Vector3.up * 1.6f) : 0f;
            bool place = person == null ? source.spatialBlend == 0f : head != null && source.spatialBlend > 0f && away < 0.3f;
            PlayCheck.Report("line " + key, right && place && loudest > 0.01f,
                $"{Where(source.clip)}, loudest {loudest:0.00}, {(person == null ? "no place" : $"{away:0.00} m from {person}'s mouth")}");
        }

        private static string Where(AudioClip clip) => clip != null ? AssetDatabase.GetAssetPath(clip).Replace("Assets/_Project/Audio/Voice/", "") : "no clip";

        // Every line, spoken by all guards at once through the same event that the guard AI raises. Their own barks are kept quiet.
        private static async Awaitable Guard(Language language)
        {
            GuardVoice[] guards = Object.FindObjectsByType<GuardVoice>(FindObjectsSortMode.None).Where(v => v.isActiveAndEnabled).ToArray();
            foreach (GuardVoice guard in guards) guard.GetComponent<GuardBrain>().enabled = false;
            var set = AssetDatabase.LoadAssetAtPath<GuardVoiceSet>("Assets/_Project/Data/Audio/GuardVoiceSet.asset");
            string wrong = "";
            float latest = 9f;
            foreach (GuardVoiceSet.Line line in set.lines)
            {
                await PlayCheck.Seconds(0.5f);
                AudioClip[] expected = language == Language.German ? line.german : line.voices;
                foreach (GuardVoice guard in guards) guard.GetComponent<GuardBrain>().Bark(line.key);
                for (int i = 0; i < 3; i++) await Awaitable.NextFrameAsync();
                foreach (GuardVoice guard in guards)
                {
                    AudioSource mouth = guard.GetComponentsInChildren<AudioSource>().First(s => s.name == "Voice");
                    latest = Mathf.Min(latest, mouth.time);
                    if (!mouth.isPlaying || mouth.time <= 0f || !expected.Contains(mouth.clip)) wrong += $"{guard.name} {line.key} -> {Where(mouth.clip)} at {mouth.time:0.00} s; ";
                }
            }
            foreach (GuardVoice guard in guards) guard.GetComponent<GuardBrain>().enabled = true;
            PlayCheck.Report("the guards' lines", wrong == "", $"{set.lines.Length} lines x {guards.Length} guards, after 3 frames all are at {latest:0.00} s or later; wrong: {(wrong == "" ? "none" : wrong)}");
        }

        private static async Awaitable Pause(AutoplayPad pad)
        {
            await PlayCheck.Until(() => source.isPlaying, 3f);
            var state = Object.FindFirstObjectByType<GameStateManager>();
            pad.Tap(GamepadButton.Start);
            for (int i = 0; i < 60 && state.State == GameState.Playing; i++) await Awaitable.NextFrameAsync();
            float before = source.time;
            for (int i = 0; i < 30; i++) await Awaitable.NextFrameAsync();
            float still = source.time;
            state.Resume();
            await PlayCheck.Seconds(0.5f);
            PlayCheck.Report("pause", before > 0f && Mathf.Abs(still - before) < 0.02f && source.time > still + 0.1f, $"{before:0.00}, 30 frames later {still:0.00}, after it {source.time:0.00} s");
        }

        private static async Awaitable Announcements(DialogueBoxView box)
        {
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            int heard = 0;
            string cut = "";
            string showing = null;
            AudioSource[] layers = Object.FindFirstObjectByType<MusicLayerController>().GetComponentsInChildren<AudioSource>();
            await PlayCheck.Seconds(3f);
            float before = layers.Max(l => l.volume), under = 1f;
            box.LineShown += (_, _, key) => showing = key;
            box.LineHidden += _ =>
            {
                if (source.isPlaying && showing != null) cut += showing + " ";
                showing = null;
            };
            while (objectives.Current != null && objectives.Current.name != "18_EscapeRoof")
            {
                string done = objectives.Current.name;
                while (objectives.Current != null && objectives.Current.name == done) objectives.Complete(objectives.Current);
                if (!(done.StartsWith("03") || done.StartsWith("05") || done.StartsWith("13") || done.StartsWith("17"))) continue;
                await PlayCheck.Until(() => showing != null, 5f);
                await Heard(showing ?? "announce.?", null);
                if (heard == 0)
                {
                    await PlayCheck.Seconds(0.6f);
                    under = layers.Max(l => l.volume);
                }
                heard++;
                await PlayCheck.Until(() => showing == null, 12f);
            }
            PlayCheck.Report("the music steps back", before > 0.1f && under < before * 0.7f, $"{before:0.00} -> {under:0.00}");
            PlayCheck.Report("announcements", heard == 4 && cut == "", $"{heard} of 4, cut off: {(cut == "" ? "none" : cut)}");
        }
    }
}
