// Edit-mode tool for the closing film (INNOVATION_PLAN P5). Menu: AXIOM/Setup/32. Add Closing Film (Academy).
//   1. "Closing" root: the film camera, the sets (ClosingSetBuilder), the violin and the radio's noise, the PlayableDirector
//      with its Timeline (Data/Story/Closing.playable), written from ClosingScript with FilmKit.
//   2. "Closing_Canvas": black bars, black, the manifesto as subtitles, the sign ∴ with Q.E.D., the skip hint.
//   3. ClosingDirector: starts the film when the last objective is done, and lets the victory screen come after it.
// Run after steps 5, 14, 16 and 23, and before step 25, which gives the manifesto its voice (step 15 does all of it). Saves
// Academy.unity. Safe to run again.
using System.Collections.Generic;
using System.Linq;
using Axiom.AI;
using Axiom.Audio;
using Axiom.Core;
using Axiom.Story;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.EditorTools
{
    public static class ClosingSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity", TimelinePath = "Assets/_Project/Data/Story/Closing.playable";
        private const string StaticPath = "Assets/_Project/Audio/SFX/World/radio_static.wav";

        private struct Screen
        {
            public CanvasGroup black, bars, title;
            public DialogueBoxView manifesto;
            public GameObject skipHint;
        }

        [MenuItem("AXIOM/Setup/32. Add Closing Film (Academy)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            Transform ui = EditorAssetUtils.FindOrCreateRoot("UI").transform;
            Transform hud = ui.Find("HUD_Canvas");
            var gameState = Object.FindFirstObjectByType<GameStateManager>();
            var music = Object.FindFirstObjectByType<MusicLayerController>();
            if (hud == null || gameState == null || music == null)
            {
                Debug.LogError("[AXIOM] HUD, GameStateManager or music missing. Run steps 5 and 13 first.");
                return;
            }

            GameObject old = GameObject.Find("Closing");
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject("Closing").transform;
            ShotCamera camera = FilmKit.Camera(root, FilmKit.ClosingCamera);
            Dictionary<string, GameObject> sets = ClosingSetBuilder.Build(root);
            AudioSource violin = FilmKit.Source(root, "Music_Violin"), radio = FilmKit.Source(root, "Music_Radio", "Voice");
            Screen screen = BuildScreen(ui);
            PlayableDirector director = FilmKit.Director(root);
            WriteTimeline(director, camera, sets, violin, radio, screen);

            var skip = AssetDatabase.LoadAllAssetsAtPath("Assets/_Project/Data/Input/InputSystem_Actions.inputactions")
                .OfType<InputActionReference>().FirstOrDefault(r => r.action != null && r.action.name == "Submit");
            var closing = director.gameObject.AddComponent<ClosingDirector>();
            EditorAssetUtils.Wire(closing, ("film", director), ("gameState", gameState), ("hud", EditorAssetUtils.GetOrAdd<CanvasGroup>(hud.gameObject)),
                ("music", music), ("skip", skip), ("skipHint", screen.skipHint));
            EditorAssetUtils.WireArray(closing, "awayDuringFilm", Away());

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log($"[AXIOM] Closing film added: {ClosingScript.Duration:0} s, {ClosingScript.Shots.Length} shots, {ClosingScript.Lines.Length} lines of the manifesto.");
        }

        // The player, everybody else, the bell with its red lamps and Kessler's loudspeaker.
        private static Object[] Away()
        {
            var alarm = Object.FindFirstObjectByType<GeneralAlarm>(FindObjectsInactive.Include);
            Object lamps = alarm != null ? new SerializedObject(alarm).FindProperty("alarmLights").objectReferenceValue : null;
            var speaker = Object.FindFirstObjectByType<LoudspeakerAnnouncer>(FindObjectsInactive.Include);
            return new Object[]
            {
                EditorAssetUtils.FindOrCreateRoot("Player"), EditorAssetUtils.FindOrCreateRoot("NPCs"), alarm != null ? alarm.gameObject : null,
                lamps, speaker != null ? speaker.gameObject : null,
            }.Where(o => o != null).ToArray();
        }

        private static Screen BuildScreen(Transform ui)
        {
            Transform old = ui.Find("Closing_Canvas");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform canvas = UiKit.ScreenCanvas(ui, "Closing_Canvas", 4).transform;
            var middle = new Vector2(0.5f, 0.5f);
            var screen = new Screen
            {
                bars = OpeningUiBuilder.Bars(canvas), black = OpeningUiBuilder.Black(canvas),
                title = OpeningUiBuilder.Title(canvas, middle, "closing.qed", "closing.qed_line"), manifesto = OpeningUiBuilder.Subtitles(canvas, "Manifesto"),
            };
            var corner = new Vector2(1f, 0f);
            TextMeshProUGUI hint = UiKit.LocalText(canvas, "SkipHint", "prompt.skip", 20f, UiKit.Paper, TextAlignmentOptions.BottomRight, FontStyles.Bold);
            UiKit.Place(hint.rectTransform, corner, corner, new Vector2(-40f, 24f), new Vector2(460f, 32f));
            screen.skipHint = hint.gameObject;
            screen.skipHint.SetActive(false);
            return screen;
        }

        private static void WriteTimeline(PlayableDirector director, ShotCamera camera, Dictionary<string, GameObject> sets, AudioSource violin,
            AudioSource radio, Screen screen)
        {
            const float end = ClosingScript.Duration;
            TimelineAsset timeline = FilmKit.NewTimeline(director, TimelinePath);
            FilmKit.Shots(director, timeline, camera, ClosingScript.Shots, end, sets);
            FilmKit.Lines(director, timeline, "Manifesto", screen.manifesto, ClosingScript.Lines.Select(l => (l.start, l.end, "", l.key)));
            FilmKit.Fade(director, timeline, "Black", screen.black, ClosingScript.Black);
            FilmKit.Fade(director, timeline, "Bars", screen.bars, (0.6f, end, 0f, 0f));
            FilmKit.Fade(director, timeline, "Sign", screen.title, (ClosingScript.SignAt, end, 0.8f, 0f));
            foreach (var (source, start, stop, from, fadeIn, fadeOut) in ClosingScript.Music)
            {
                bool noise = source == "Radio"; // it crackles on under the words, without losing its brightness
                FilmMusicTrack track = FilmKit.MusicTrack(director, timeline, source, noise ? radio : violin);
                FilmKit.Music(track, noise ? AssetDatabase.LoadAssetAtPath<AudioClip>(StaticPath) : FilmKit.Piece("peastman_Lament.ogg"),
                    (start, stop, from, fadeIn, fadeOut), noise ? 0.7f : 0.8f, noise ? 0.6f : 0.08f, noise ? 6000f : 600f, ClosingScript.Lines);
            }
            EditorUtility.SetDirty(timeline);
            AssetDatabase.SaveAssets();
        }
    }
}
