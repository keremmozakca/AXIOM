// OPENING CHECK — watches the opening film once in real time. Menu: AXIOM/Debug/Check Opening (Play mode, Academy, at the start
// of a new game). Saves a picture of every shot (soon after its start, in its middle, near its end) to Screenshots/Opening and
// writes "[CHECK]" lines: does every shot stand where the script says, is every text inside its box, how many pictures per
// second, and does the camera go over into the lecture without a jump.
// "Check Opening (German)" is the same in German. "Check Opening (Skip)" tests the skip key: film -> lecture -> game.
using System.IO;
using System.Linq;
using System.Reflection;
using Axiom.Core;
using Axiom.EditorTools.Autoplay;
using Axiom.Story;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Playables;

namespace Axiom.EditorTools
{
    public static class OpeningCheck
    {
        private static string Folder => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots", "Opening"));

        [MenuItem("AXIOM/Debug/Check Opening", true), MenuItem("AXIOM/Debug/Check Opening (German)", true), MenuItem("AXIOM/Debug/Check Opening (Skip)", true)]
        private static bool CanRun() => Application.isPlaying;

        [MenuItem("AXIOM/Debug/Check Opening")]
        private static void English() => Watch(Language.English);

        [MenuItem("AXIOM/Debug/Check Opening (German)")]
        private static void German() => Watch(Language.German);

        private static async void Watch(Language language)
        {
            Application.runInBackground = true;
            LanguageSettings settings = LocalizationSetupTool.LoadOrCreateSettings();
            Language chosen = settings.Current;
            Directory.CreateDirectory(Folder);
            try
            {
                var prologue = Object.FindFirstObjectByType<PrologueDirector>();
                PlayableDirector film = GameObject.Find("Opening/Director").GetComponent<PlayableDirector>();
                if (!prologue.IsFilm)
                {
                    PlayCheck.Report("the film is running", false, "start a new game first");
                    return;
                }
                settings.Select(language);
                film.time = 0;
                Transform eye = Camera.main.transform;
                TMP_Text[] texts = GameObject.Find("Opening_Canvas").GetComponentsInChildren<TMP_Text>(true);
                OpeningScript.Shot[] shots = OpeningScript.Shots;
                float drift = 0f;
                var sound = new FilmSoundCheck();
                for (int i = 0; i < shots.Length; i++)
                {
                    float start = shots[i].Start, end = i + 1 < shots.Length ? shots[i + 1].Start : OpeningScript.Duration, length = end - start;
                    float worst = 0f, seconds = 0f;
                    int frames = 0, taken = 0;
                    float[] at = { start + 0.3f, start + length * 0.5f, end - 0.35f };
                    bool fits = true;
                    while (prologue.IsFilm && film.time < end - 0.05f)
                    {
                        await Awaitable.EndOfFrameAsync();
                        frames++;
                        seconds += Time.unscaledDeltaTime;
                        drift = Mathf.Max(drift, Drift(film.time));
                        sound.Listen((float)film.time);
                        if (film.time > start + 0.1f) worst = Mathf.Max(worst, Off(eye.position, shots[i].Camera, (float)film.time - start, length));
                        if (taken >= at.Length || film.time < at[taken]) continue;
                        fits &= texts.All(Fits);
                        ScreenCapture.CaptureScreenshot(Path.Combine(Folder, $"{(language == Language.German ? "de" : "en")}_{i + 1:00}{(char)('a' + taken)}.png"));
                        taken++;
                    }
                    PlayCheck.Report($"shot {i + 1} {shots[i].Set}", worst < 0.3f && fits && taken == at.Length,
                        $"camera at most {worst:0.00} m off its path, texts {(fits ? "fit" : "do not fit")}, {frames / Mathf.Max(seconds, 0.01f):0} FPS in the Editor");
                }

                PlayCheck.Report("the music keeps time", drift < 0.3f, $"at most {drift:0.00} s off (after its first half second)");
                sound.Report();

                Vector3 last = eye.position;
                float jump = 0f, turn = 0f;
                Quaternion lastTurn = eye.rotation;
                for (int i = 0; i < 40; i++)
                {
                    await Awaitable.EndOfFrameAsync();
                    jump = Mathf.Max(jump, Vector3.Distance(last, eye.position));
                    turn = Mathf.Max(turn, Quaternion.Angle(lastTurn, eye.rotation));
                    last = eye.position;
                    lastTurn = eye.rotation;
                }
                PlayCheck.Report("film -> lecture", !prologue.IsFilm && prologue.IsPlaying && jump < 0.05f && turn < 0.5f, $"largest step of the camera {jump:0.000} m, {turn:0.00} degrees");
                Transform patrol = GameObject.Find("NPCs/Guard_GrandCorridor").transform;
                Vector3 before = patrol.position;
                await PlayCheck.Seconds(5f);
                PlayCheck.Report("the corridor guard is back on his round", Vector3.Distance(before, patrol.position) > 1f, $"{Vector3.Distance(before, patrol.position):0.0} m in 5 s");
                PlayCheck.Report("the film's people are gone", !Object.FindObjectsByType<PosedActor>(FindObjectsSortMode.None).Any(), "");
            }
            finally
            {
                settings.Select(chosen);
                Debug.Log("[CHECK] end of report");
            }
        }

        [MenuItem("AXIOM/Debug/Check Opening (Skip)")]
        private static async void Skip()
        {
            Application.runInBackground = true;
            var pad = new AutoplayPad();
            EditorApplication.update += pad.Send;
            try
            {
                var prologue = Object.FindFirstObjectByType<PrologueDirector>();
                PlayCheck.Report("the film is running", prologue.IsFilm, "");
                await PauseStopsMusic();
                pad.Tap(GamepadButton.South);
                await PlayCheck.Until(() => !prologue.IsFilm, 2f);
                await Awaitable.EndOfFrameAsync();
                Vector3 eye = Camera.main.transform.position;
                PlayCheck.Report("first press: the lecture", prologue.IsPlaying && !prologue.IsFilm && Vector3.Distance(eye, OpeningScript.LectureEye) < 0.05f, $"camera at {eye}");
                CanvasGroup[] screen = GameObject.Find("Opening_Canvas").GetComponentsInChildren<CanvasGroup>();
                await PlayCheck.Seconds(0.7f);
                PlayCheck.Report("nothing of the film is left on the screen", screen.All(g => g.alpha < 0.01f), string.Join(", ", screen.Where(g => g.alpha >= 0.01f).Select(g => g.name)));
                pad.Tap(GamepadButton.South);
                await PlayCheck.Until(() => !prologue.IsPlaying, 2f);
                await PlayCheck.Seconds(2.5f);
                PlayCheck.Report("second press: the game", !prologue.IsPlaying && Camera.main.GetComponent<CinemachineBrain>().ActiveVirtualCamera.Name != "Cam_Lecture",
                    $"camera {Camera.main.GetComponent<CinemachineBrain>().ActiveVirtualCamera.Name}, input back: {Object.FindFirstObjectByType<Axiom.Player.PlayerInputReader>().enabled}");
            }
            finally
            {
                EditorApplication.update -= pad.Send;
                pad.Dispose();
                Debug.Log("[CHECK] end of report");
            }
        }

        // The march is tied to the shots: it has to stand still with the picture.
        private static async Awaitable PauseStopsMusic()
        {
            var film = GameObject.Find("Opening/Director").GetComponent<PlayableDirector>();
            var march = GameObject.Find("Opening/Music_March").GetComponent<AudioSource>();
            film.time = 16;
            await PlayCheck.Seconds(0.5f);
            float playing = 0f; // the loudest moment of a second: the march has rests
            for (float until = Time.time + 1f; Time.time < until; playing = Mathf.Max(playing, Loudness(march))) await Awaitable.NextFrameAsync();
            var state = Object.FindFirstObjectByType<GameStateManager>();
            MethodInfo set = typeof(GameStateManager).GetMethod("SetState", BindingFlags.Instance | BindingFlags.NonPublic);
            set.Invoke(state, new object[] { GameState.Paused });
            await Awaitable.WaitForSecondsAsync(0f);
            for (float until = Time.realtimeSinceStartup + 1f; Time.realtimeSinceStartup < until;) await Awaitable.NextFrameAsync();
            double before = film.time;
            float paused = Loudness(march);
            set.Invoke(state, new object[] { GameState.Playing });
            float after = 0f;
            for (float until = Time.time + 1f; Time.time < until; after = Mathf.Max(after, Loudness(march))) await Awaitable.NextFrameAsync();
            PlayCheck.Report("pause stops picture and music", playing > 0.001f && paused < 0.0001f && after > 0.001f && film.time - before < 1.5,
                $"loudness playing {playing:0.000}, paused {paused:0.000}, after it {after:0.000}; film at {before:0.0} s, then {film.time:0.0} s");
        }

        // Seconds between what the music plays and what the script asks for at this moment.
        private static float Drift(double time)
        {
            float worst = 0f;
            foreach ((string source, float start, float end, float from, float _, float _) in OpeningScript.Music)
                if (time > start + 0.5f && time < end - 0.2f)
                    worst = Mathf.Max(worst, Mathf.Abs(GameObject.Find("Opening/Music_" + source).GetComponent<AudioSource>().time - (from + (float)time - start)));
            return worst;
        }

        private static float Loudness(AudioSource source)
        {
            var samples = new float[1024];
            source.GetOutputData(samples, 0);
            return Mathf.Sqrt(samples.Average(s => s * s));
        }

        // How far the camera is from its path at this moment.
        private static float Off(Vector3 eye, CameraShot shot, float time, float length)
        {
            float t = Mathf.Clamp01(time / length);
            if (shot.soft) t = Mathf.SmoothStep(0f, 1f, t);
            return Vector3.Distance(eye, Vector3.Lerp(shot.from, shot.to, t));
        }

        private static bool Fits(TMP_Text text)
        {
            if (string.IsNullOrEmpty(text.text)) return true;
            Vector2 drawn = text.textBounds.size, box = text.rectTransform.rect.size;
            return !text.isTextOverflowing && drawn.x <= box.x + 1f && drawn.y <= box.y + 1f;
        }
    }
}
