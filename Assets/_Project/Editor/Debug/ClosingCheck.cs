// CLOSING CHECK — the end of the game (INNOVATION_PLAN P5): escape -> film -> manifesto -> newspaper. Play mode, Academy, at the
// start of a new game; it finishes all objectives itself. Menu: AXIOM/Debug/...
//   Check Closing, Check Closing (German) : the whole film (FilmWatch), who is switched off, that Kessler and the bell are quiet,
//                                           and that the newspaper comes with the time from before the film.
//   Check Closing (Skip)                  : the skip key does nothing at first; pause holds the film; then one press leads to the
//                                           newspaper and does not press its button.
//   Preview Closing Shots                 : in edit mode, first and last picture of every shot to Screenshots/LevelShots/50_*.
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Axiom.Audio;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Story;
using Axiom.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

namespace Axiom.EditorTools
{
    public static class ClosingCheck
    {
        [MenuItem("AXIOM/Debug/Check Closing", true), MenuItem("AXIOM/Debug/Check Closing (German)", true), MenuItem("AXIOM/Debug/Check Closing (Skip)", true)]
        private static bool CanRun() => Application.isPlaying;

        [MenuItem("AXIOM/Debug/Check Closing")]
        private static void English() => Watch(Language.English);

        [MenuItem("AXIOM/Debug/Check Closing (German)")]
        private static void German() => Watch(Language.German);

        private static async void Watch(Language language)
        {
            Application.runInBackground = true;
            LanguageSettings settings = LocalizationSetupTool.LoadOrCreateSettings();
            Language chosen = settings.Current;
            using var check = new PlayCheck();
            try
            {
                settings.Select(language);
                var game = Object.FindFirstObjectByType<GameStateManager>();
                var closing = Object.FindFirstObjectByType<ClosingDirector>();
                var stats = Object.FindFirstObjectByType<RunStats>();
                await Escape(check);
                float time = stats.Seconds;
                PlayCheck.Report("escape -> film", game.State == GameState.Closing && closing.IsPlaying, $"state {game.State}");
                WatchTheRest(closing);
                await new FilmWatch
                {
                    Shots = ClosingScript.Shots, Duration = ClosingScript.Duration, Lines = ClosingScript.Lines, Music = ClosingScript.Music,
                    Root = "Closing", Pictures = language == Language.German ? "closing_de" : "closing_en",
                }.Run(() => closing.IsPlaying);
                await PlayCheck.Until(() => !closing.IsPlaying, 2f);
                await Newspaper(game, stats, time, "newspaper_" + language);
            }
            finally
            {
                settings.Select(chosen);
            }
        }

        // Two seconds into the film, while FilmWatch looks at the pictures.
        private static async void WatchTheRest(ClosingDirector closing)
        {
            await PlayCheck.Seconds(2.5f);
            GameObject[] away = Away(closing);
            PlayCheck.Report("everybody is switched off", away.Length == 5 && away.All(g => !g.activeSelf), string.Join(", ", away.Select(g => g.name)));
            PlayCheck.Report("the HUD is gone", GameObject.Find("HUD_Canvas").GetComponent<CanvasGroup>().alpha < 0.01f, "");
            string[] allowed = { "StoryVoice", "Music_Violin", "Music_Radio" };
            string[] heard = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None)
                .Where(s => s.isPlaying && !allowed.Contains(s.name) && OpeningCheck.Loudness(s) > 0.001f).Select(s => s.name).ToArray();
            Debug.Log($"[CHECK] also heard in the film: {(heard.Length > 0 ? string.Join(", ", heard) : "nothing")}");
            float box = GameObject.Find("DialogueBox").GetComponent<CanvasGroup>().alpha;
            PlayCheck.Report("Kessler does not talk into it", box < 0.01f, $"dialogue box at {box:0.00}");
        }

        [MenuItem("AXIOM/Debug/Check Closing (Skip)")]
        private static async void Skip()
        {
            Application.runInBackground = true;
            using var check = new PlayCheck();
            var game = Object.FindFirstObjectByType<GameStateManager>();
            var closing = Object.FindFirstObjectByType<ClosingDirector>();
            var stats = Object.FindFirstObjectByType<RunStats>();
            await Escape(check);
            float time = stats.Seconds;
            check.Health.TakeDamage(1000f, Vector3.zero);
            check.Pad.Tap(GamepadButton.South);
            await PlayCheck.Seconds(1f);
            PlayCheck.Report("too early a press does nothing, nor does a last bullet", game.State == GameState.Closing && closing.IsPlaying, $"state {game.State}");
            await PlayCheck.Seconds(3f);

            var film = GameObject.Find("Closing/Director").GetComponent<UnityEngine.Playables.PlayableDirector>();
            var radio = GameObject.Find("Closing/Music_Radio").GetComponent<AudioSource>();
            var voice = Object.FindFirstObjectByType<LineVoice>().GetComponent<AudioSource>();
            bool spoke = voice.isPlaying;
            check.Pad.Tap(GamepadButton.Start);
            for (float until = Time.realtimeSinceStartup + 1f; Time.realtimeSinceStartup < until;) await Awaitable.NextFrameAsync();
            double at = film.time;
            for (float until = Time.realtimeSinceStartup + 1f; Time.realtimeSinceStartup < until;) await Awaitable.NextFrameAsync();
            PlayCheck.Report("pause holds picture, radio and voice", game.State == GameState.Paused && film.time - at < 0.01 && !radio.isPlaying && spoke && !voice.isPlaying,
                $"state {game.State}, film at {at:0.0} s");
            check.Pad.Tap(GamepadButton.Start);
            await PlayCheck.Until(() => game.State == GameState.Closing, 1f);
            for (float until = Time.realtimeSinceStartup + 1f; Time.realtimeSinceStartup < until;) await Awaitable.NextFrameAsync();
            PlayCheck.Report("it goes on after the pause", game.State == GameState.Closing && film.time > at + 0.5 && voice.isPlaying && radio.isPlaying, $"state {game.State}, film at {film.time:0.0} s");

            check.Pad.Tap(GamepadButton.South);
            for (float until = Time.realtimeSinceStartup + 1f; Time.realtimeSinceStartup < until && game.State == GameState.Closing;) await Awaitable.NextFrameAsync();
            await Newspaper(game, stats, time, "newspaper_skip");
            PlayCheck.Report("the manifesto is silent", !voice.isPlaying && !radio.isPlaying, "");
        }

        // From the start of the game to its last objective; the player is where the game left him.
        private static async Awaitable Escape(PlayCheck check)
        {
            await check.Begin();
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            while (objectives.Current != null)
            {
                bool broadcast = objectives.Current.name.Contains("Broadcast");
                objectives.Complete(objectives.Current);
                if (broadcast) await PlayCheck.Seconds(4f); // the bell tolls and Kessler starts to talk
                else if (objectives.Current != null) await PlayCheck.Seconds(0.15f);
            }
        }

        // The scene must still be there a moment later: the key that skips the film must not press "Play again".
        private static async Awaitable Newspaper(GameStateManager game, RunStats stats, float time, string picture)
        {
            for (float until = Time.realtimeSinceStartup + 2f; Time.realtimeSinceStartup < until;) await Awaitable.NextFrameAsync();
            bool there = game != null && game.State == GameState.Victory;
            CanvasGroup page = there ? Object.FindFirstObjectByType<VictoryView>().GetComponentInChildren<CanvasGroup>() : null;
            PlayCheck.Report("film -> newspaper", there && page.alpha > 0.99f, there ? "" : "the scene has been left or the state is wrong");
            if (!there) return;
            PlayCheck.Report("the film does not count as playing time", Mathf.Abs(stats.Seconds - time) < 0.01f, $"{time:0.0} s before, {stats.Seconds:0.0} s now");
            CanvasGroup[] left = GameObject.Find("Closing_Canvas").GetComponentsInChildren<CanvasGroup>();
            PlayCheck.Report("nothing of the film is left on the screen", left.All(g => g.alpha < 0.01f), string.Join(", ", left.Where(g => g.alpha >= 0.01f).Select(g => g.name)));
            var layers = (AudioSource[])typeof(MusicLayerController).GetField("layers", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Object.FindFirstObjectByType<MusicLayerController>());
            PlayCheck.Report("quiet music under the newspaper", layers[0].volume > 0.1f && layers.Skip(1).All(l => l.volume < 0.01f), string.Join(" / ", layers.Select(l => l.volume.ToString("0.00"))));
            PlayCheck.Screen(picture);
        }

        private static GameObject[] Away(ClosingDirector closing) =>
            (GameObject[])typeof(ClosingDirector).GetField("awayDuringFilm", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(closing);

        [MenuItem("AXIOM/Debug/Preview Closing Shots", true)]
        private static bool CanPreview() => !Application.isPlaying;

        [MenuItem("AXIOM/Debug/Preview Closing Shots")]
        private static async void Preview()
        {
            Transform sets = GameObject.Find("Closing").transform.Find("Sets");
            for (int i = 0; i < ClosingScript.Shots.Length; i++)
            {
                OpeningScript.Shot shot = ClosingScript.Shots[i];
                GameObject set = shot.Set != "" ? sets.Find("Set_" + shot.Set).gameObject : null;
                if (set != null) set.SetActive(true);
                LevelShotsTool.Capture(shot.Camera.fieldOfView.x, ($"50_Closing_{i + 1}a", shot.Camera.from, shot.Camera.lookFrom));
                await Task.Delay(400); // the graphics card gives the memory of a picture back only some frames later
                LevelShotsTool.Capture(shot.Camera.fieldOfView.y, ($"50_Closing_{i + 1}b", shot.Camera.to, shot.Camera.lookTo));
                if (set != null) set.SetActive(false);
                await Task.Delay(400);
            }
            Debug.Log("[CHECK] end of report");
        }
    }
}
