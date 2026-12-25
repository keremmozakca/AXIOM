// FILM WATCH — watches one of the two films in real time, for "Check Opening" and "Check Closing". Saves a picture of every shot
// (soon after its start, in its middle, near its end) to Screenshots/Opening and writes "[CHECK]" lines: does every shot stand
// where the script says, is every text inside its box, how many pictures per second, does the music keep time, is the voice
// understood over it (FilmSoundCheck).
using System;
using System.IO;
using System.Linq;
using Axiom.Story;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;

namespace Axiom.EditorTools
{
    public class FilmWatch
    {
        public OpeningScript.Shot[] Shots;
        public float Duration;
        public (float start, float end, string key)[] Lines;
        public (string source, float start, float end, float from, float fadeIn, float fadeOut)[] Music;
        public string Root;     // the film in the scene: Root/Director and Root/Music_<source>
        public string Pictures; // how their names begin

        public PlayableDirector Film => GameObject.Find(Root + "/Director").GetComponent<PlayableDirector>();

        public async Awaitable Run(Func<bool> running)
        {
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots", "Opening"));
            Directory.CreateDirectory(folder);
            PlayableDirector film = Film;
            Transform eye = Camera.main.transform;
            TMP_Text[] texts = GameObject.Find(Root + "_Canvas").GetComponentsInChildren<TMP_Text>(true);
            var sources = Music.Select(m => GameObject.Find($"{Root}/Music_{m.source}").GetComponent<AudioSource>()).ToArray();
            float drift = 0f;
            var sound = new FilmSoundCheck(Lines);
            for (int i = 0; i < Shots.Length; i++)
            {
                float start = Shots[i].Start, end = i + 1 < Shots.Length ? Shots[i + 1].Start : Duration, length = end - start;
                float worst = 0f, seconds = 0f;
                int frames = 0, taken = 0;
                float[] at = { start + 0.3f, start + length * 0.5f, end - 0.35f };
                bool fits = true;
                while (running() && film.time < end - 0.05f)
                {
                    await Awaitable.EndOfFrameAsync();
                    if (!running()) break;
                    frames++;
                    seconds += Time.unscaledDeltaTime;
                    drift = Mathf.Max(drift, Drift(sources, film.time));
                    sound.Listen((float)film.time);
                    if (film.time > start + 0.1f) worst = Mathf.Max(worst, Off(eye.position, Shots[i].Camera, (float)film.time - start, length));
                    if (taken >= at.Length || film.time < at[taken]) continue;
                    fits &= texts.All(Fits);
                    ScreenCapture.CaptureScreenshot(Path.Combine(folder, $"{Pictures}_{i + 1:00}{(char)('a' + taken)}.png"));
                    taken++;
                }
                PlayCheck.Report($"shot {i + 1} {Shots[i].Set}", worst < 0.3f && fits && taken == at.Length,
                    $"camera at most {worst:0.00} m off its path, texts {(fits ? "fit" : "do not fit")}, {frames / Mathf.Max(seconds, 0.01f):0} FPS in the Editor");
            }
            PlayCheck.Report("the music keeps time", drift < 0.3f, $"at most {drift:0.00} s off (after its first half second)");
            sound.Report();
        }

        // Seconds between what the music plays and what the script asks for at this moment.
        private float Drift(AudioSource[] sources, double time)
        {
            float worst = 0f;
            for (int i = 0; i < Music.Length; i++)
                if (time > Music[i].start + 0.5f && time < Music[i].end - 0.2f)
                    worst = Mathf.Max(worst, Mathf.Abs(sources[i].time - (Music[i].from + (float)time - Music[i].start)));
            return worst;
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
