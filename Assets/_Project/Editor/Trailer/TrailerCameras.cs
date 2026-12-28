// TRAILER CAMERAS — records the pictures of the trailer in Play mode, one JPG per frame, independent of how fast the computer is:
// Time.captureDeltaTime makes the game wait for the recorder, so 30 pictures are always one second of the game.
//   The cameras are written in Tools/trailer/cameras.txt (no compiling to move one), one per line:
//     scene.name ; frame ; eye > eye ; look > look ; view > view ; focus > focus ; from > to (seconds of the scene)
//     frame : W = world, P = moves with the player, p = the player's place when the scene starts, G / g = the same for the scene's
//             other person or thing, M = copies the game's own camera (the films). Numbers of P, p, G, g: right, up, forward.
//     focus : distance (m) at which the picture is sharp; 0 = everything is sharp.
//   "size 1920 1080", "every 1" (record each n-th frame, for a quick look) and "scenes a b c" are the settings.
// Several cameras can film one scene at once. Pictures: Screenshots/Trailer/<scene.name>/0001.jpg. Used by TrailerScenes. Editor-only.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public sealed class TrailerCameras : IDisposable
    {
        public const float Rate = 30f;
        private const int Oversize = 4; // drawn 4/3 as large and scaled down: smooth edges without another anti-aliasing pass

        private sealed class View
        {
            public string Name;
            public char Frame;
            public Vector3 EyeFrom, EyeTo, LookFrom, LookTo;
            public Vector2 Field, Focus, Time;
            public int Pictures;
        }

        public readonly string[] Scenes;
        public static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots", "Trailer"));

        private readonly List<View> views = new List<View>();
        private readonly int every = 1;
        private readonly Camera camera, game;
        private readonly RenderTexture large, small;
        private readonly Texture2D image;
        private readonly Volume lens;
        private readonly DepthOfField sharpness;

        public TrailerCameras(string list)
        {
            int width = 1920, height = 1080;
            foreach (string line in File.ReadAllLines(list).Select(l => l.Split('#')[0].Trim()).Where(l => l.Length > 0))
            {
                string[] word = line.Split(' ');
                if (word[0] == "size") (width, height) = (int.Parse(word[1]), int.Parse(word[2]));
                else if (word[0] == "every") every = int.Parse(word[1]);
                else if (word[0] == "scenes") Scenes = word.Skip(1).ToArray();
                else views.Add(Read(line));
            }

            game = Camera.main;
            var go = new GameObject("TrailerCamera") { hideFlags = HideFlags.DontSave };
            camera = go.AddComponent<Camera>();
            camera.CopyFrom(game);
            camera.enabled = false;
            camera.useOcclusionCulling = false;
            UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            large = new RenderTexture(width * Oversize / 3, height * Oversize / 3, 24, RenderTextureFormat.ARGB32);
            small = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
            image = new Texture2D(width, height, TextureFormat.RGB24, false);
            camera.targetTexture = large;

            lens = go.AddComponent<Volume>();
            lens.isGlobal = true;
            lens.priority = 100f;
            lens.weight = 0f;
            sharpness = lens.profile.Add<DepthOfField>(true);
            sharpness.mode.value = DepthOfFieldMode.Bokeh;
            sharpness.focalLength.value = 60f;
            sharpness.aperture.value = 3.2f;
            Time.captureDeltaTime = 1f / Rate;
        }

        public void Dispose()
        {
            Time.captureDeltaTime = 0f;
            if (game != null) game.enabled = true;
            Object.Destroy(camera.gameObject);
            large.Release();
            small.Release();
            Object.Destroy(image);
        }

        // Films `seconds` of the scene. slow = 2 shows it at half speed. each(t) runs before every frame and may steer somebody.
        // clock: the time that from > to of the cameras means, when it is not the time since the scene started (the films).
        public async Awaitable Film(string scene, float seconds, Transform player, Transform other = null, float slow = 1f,
            Action<float> each = null, Func<float> clock = null)
        {
            View[] mine = views.Where(v => v.Name.StartsWith(scene + ".")).ToArray();
            foreach (View view in mine)
            {
                string folder = Path.Combine(Root, view.Name);
                if (Directory.Exists(folder)) foreach (string old in Directory.GetFiles(folder, "*.jpg")) File.Delete(old);
                Directory.CreateDirectory(folder);
                view.Pictures = 0;
            }
            (Vector3, Quaternion) playerStart = Place(player), otherStart = Place(other);
            Time.captureDeltaTime = 1f / (Rate * slow);
            int frames = Mathf.RoundToInt(seconds * Rate);
            for (int i = 0; i < frames; i++)
            {
                each?.Invoke(i / Rate);
                await Awaitable.EndOfFrameAsync();
                float now = clock != null ? clock() : i / Rate;
                if (i % every != 0) continue;
                foreach (View view in mine)
                    if (now >= view.Time.x && now < view.Time.y) Shoot(view, now, player, other, playerStart, otherStart);
            }
            Time.captureDeltaTime = 1f / Rate;
            Debug.Log($"[TRAILER] {scene}: {string.Join(", ", mine.Select(v => $"{v.Name} {v.Pictures}"))}");
        }

        private void Shoot(View view, float now, Transform player, Transform other, (Vector3, Quaternion) playerStart, (Vector3, Quaternion) otherStart)
        {
            float t = Mathf.Clamp01((now - view.Time.x) / Mathf.Max(0.01f, view.Time.y - view.Time.x));
            if (view.Frame == 'M')
            {
                camera.transform.SetPositionAndRotation(game.transform.position, game.transform.rotation);
                camera.fieldOfView = game.fieldOfView;
                lens.weight = 0f;
            }
            else
            {
                (Vector3 at, Quaternion turned) = view.Frame switch
                {
                    'P' => (player.position, playerStart.Item2),
                    'p' => playerStart,
                    'G' => (other.position, otherStart.Item2),
                    'g' => otherStart,
                    _ => (Vector3.zero, Quaternion.identity),
                };
                Vector3 eye = at + turned * Vector3.Lerp(view.EyeFrom, view.EyeTo, t), look = at + turned * Vector3.Lerp(view.LookFrom, view.LookTo, t);
                // A hand holds the camera.
                look += new Vector3(Mathf.PerlinNoise(now * 0.9f, 3f) - 0.5f, Mathf.PerlinNoise(7f, now * 0.8f) - 0.5f, 0f) * (0.025f * Vector3.Distance(eye, look));
                camera.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye));
                camera.fieldOfView = Mathf.Lerp(view.Field.x, view.Field.y, t);
                float focus = Mathf.Lerp(view.Focus.x, view.Focus.y, t);
                lens.weight = focus > 0f ? 1f : 0f;
                sharpness.focusDistance.value = Mathf.Max(0.1f, focus);
            }
            camera.Render();
            lens.weight = 0f;
            Graphics.Blit(large, small);
            RenderTexture.active = small;
            image.ReadPixels(new Rect(0, 0, small.width, small.height), 0, 0);
            RenderTexture.active = null;
            view.Pictures++;
            File.WriteAllBytes(Path.Combine(Root, view.Name, $"{view.Pictures:0000}.jpg"), image.EncodeToJPG(95));
        }

        private static (Vector3, Quaternion) Place(Transform t) =>
            t == null ? (Vector3.zero, Quaternion.identity) : (t.position, Quaternion.Euler(0f, t.eulerAngles.y, 0f));

        private static View Read(string line)
        {
            string[] part = line.Split(';').Select(p => p.Trim()).ToArray();
            var view = new View { Name = part[0], Frame = part[1][0], Time = new Vector2(0f, 1000f) };
            if (view.Frame != 'M')
            {
                (view.EyeFrom, view.EyeTo) = (Point(Ends(part[2])[0]), Point(Ends(part[2])[1]));
                (view.LookFrom, view.LookTo) = (Point(Ends(part[3])[0]), Point(Ends(part[3])[1]));
                view.Field = Pair(part[4]);
                view.Focus = Pair(part[5]);
            }
            if (part.Length > 6 || view.Frame == 'M') view.Time = Pair(part[^1]);
            return view;
        }

        private static string[] Ends(string text)
        {
            string[] end = text.Split('>');
            return new[] { end[0], end[^1] };
        }

        private static Vector2 Pair(string text) => new Vector2(Number(Ends(text)[0]), Number(Ends(text)[1]));

        private static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        private static Vector3 Point(string text)
        {
            float[] n = text.Split(',').Select(Number).ToArray();
            return new Vector3(n[0], n[1], n[2]);
        }
    }
}
