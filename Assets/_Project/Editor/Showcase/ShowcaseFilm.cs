// SHOWCASE FILM — records what the player sees and hears, independent of how fast the computer is: Time.captureDeltaTime makes
// the game wait for the recorder, so 30 pictures are always one second of the game, and AudioRenderer hands over the sound of
// exactly that time. For every clip it writes to Screenshots/Showcase/<clip>/:
//   0001.jpg ...  the Game view with the HUD (or the picture of the free camera, when View is set);
//   b0001.jpg ... a second picture from outside, when Second is set;
//   sound.wav     the game's own sound;
//   log.jsonl     one line per picture: pressed buttons, the watched guard, the music layers, the events (ShowcaseLog).
// Start(clip) and Stop() may be called at any time; the scenes simply play on in between. Editor-only, nothing is saved.
using System;
using System.IO;
using System.Text;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public readonly struct CameraPlace
    {
        public readonly Vector3 Eye, Look;
        public readonly float Field;

        public CameraPlace(Vector3 eye, Vector3 look, float field = 50f) => (Eye, Look, Field) = (eye, look, field);

        public static CameraPlace Between(CameraPlace a, CameraPlace b, float t) =>
            new CameraPlace(Vector3.Lerp(a.Eye, b.Eye, t), Vector3.Lerp(a.Look, b.Look, t), Mathf.Lerp(a.Field, b.Field, t));
    }

    public sealed class ShowcaseFilm : IDisposable
    {
        public const int Rate = 30, Width = 1600, Height = 900;
        public static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots", "Showcase"));

        public Func<float, CameraPlace> View;   // the picture comes from here (no HUD); null = the Game view
        public Func<float, CameraPlace> Second; // one more picture from outside; the seconds of the clip go in
        public Action BeforePicture;     // the senses are drawn for this camera position
        public readonly ShowcaseLog Log = new ShowcaseLog();
        public float Seconds => pictures / (float)Rate;

        private readonly RenderTexture large, small;
        private readonly Texture2D image;
        private Camera camera;
        private string clip;
        private int pictures, samples;
        private FileStream sound;
        private StreamWriter lines;
        private bool alive = true;

        public ShowcaseFilm()
        {
            large = new RenderTexture(Width * 4 / 3, Height * 4 / 3, 24, RenderTextureFormat.ARGB32);
            small = new RenderTexture(Width, Height, 0, RenderTextureFormat.ARGB32);
            image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            Time.captureDeltaTime = 1f / Rate;
            AudioRenderer.Start();
            Pump();
        }

        public void Dispose()
        {
            Stop();
            alive = false;
            AudioRenderer.Stop();
            Time.captureDeltaTime = 0f;
            if (camera != null) Object.Destroy(camera.gameObject);
            large.Release();
            small.Release();
            Object.Destroy(image);
        }

        public void Start(string name)
        {
            Stop();
            string folder = Path.Combine(Root, name);
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.jpg")) File.Delete(old);
            sound = new FileStream(Path.Combine(folder, "sound.wav"), FileMode.Create);
            sound.Write(new byte[44], 0, 44);
            lines = new StreamWriter(Path.Combine(folder, "log.jsonl"), false, new UTF8Encoding(false));
            Log.Clear();
            pictures = samples = 0;
            clip = name;
        }

        public void Stop()
        {
            if (clip == null) return;
            Debug.Log($"[SHOWCASE] {clip}: {pictures} pictures, {samples / (float)AudioSettings.outputSampleRate:0.00} s of sound");
            clip = null;
            lines.Dispose();
            sound.Position = 0;
            using (var w = new BinaryWriter(sound))
            {
                int rate = AudioSettings.outputSampleRate, bytes = samples * 4;
                w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + bytes); w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                w.Write(16); w.Write((short)1); w.Write((short)2); w.Write(rate); w.Write(rate * 4); w.Write((short)4); w.Write((short)16);
                w.Write(Encoding.ASCII.GetBytes("data")); w.Write(bytes);
            }
            View = Second = null;
        }

        private async void Pump()
        {
            while (alive && Application.isPlaying)
            {
                await Awaitable.EndOfFrameAsync();
                if (!alive) return;
                Sound();
                if (clip == null) continue;
                try
                {
                    pictures++;
                    string folder = Path.Combine(Root, clip);
                    if (View != null) Outside(View(Seconds), Path.Combine(folder, $"{pictures:0000}.jpg"));
                    else
                    {
                        Texture2D screen = ScreenCapture.CaptureScreenshotAsTexture();
                        File.WriteAllBytes(Path.Combine(folder, $"{pictures:0000}.jpg"), screen.EncodeToJPG(92));
                        Object.Destroy(screen);
                    }
                    if (Second != null) Outside(Second(Seconds), Path.Combine(folder, $"b{pictures:0000}.jpg"));
                    lines.WriteLine(Log.Line(pictures));
                }
                catch (Exception problem)
                {
                    Debug.LogException(problem);
                }
            }
        }

        // The sound of this frame. It has to be fetched in every frame, also between the clips.
        private void Sound()
        {
            int count = AudioRenderer.GetSampleCountForCaptureFrame();
            if (count <= 0) return;
            using var buffer = new NativeArray<float>(count * 2, Allocator.Temp);
            if (!AudioRenderer.Render(buffer) || clip == null) return;
            var bytes = new byte[count * 4];
            for (int i = 0; i < count * 2; i++)
            {
                short value = (short)(Mathf.Clamp(buffer[i], -1f, 1f) * 32767f);
                bytes[i * 2] = (byte)value;
                bytes[i * 2 + 1] = (byte)(value >> 8);
            }
            sound.Write(bytes, 0, bytes.Length);
            samples += count;
        }

        private void Outside(CameraPlace shot, string file)
        {
            if (camera == null) camera = MakeCamera(); // it goes with the scene
            camera.transform.SetPositionAndRotation(shot.Eye, Quaternion.LookRotation(shot.Look - shot.Eye));
            camera.fieldOfView = shot.Field;
            camera.Render();
            Graphics.Blit(large, small);
            RenderTexture.active = small;
            image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes(file, image.EncodeToJPG(92));
        }

        private Camera MakeCamera()
        {
            var made = new GameObject("ShowcaseCamera") { hideFlags = HideFlags.DontSave }.AddComponent<Camera>();
            made.CopyFrom(Camera.main);
            made.enabled = false;
            made.useOcclusionCulling = false; // the baked culling knows only the player's places
            UniversalAdditionalCameraData data = made.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            made.targetTexture = large;
            return made;
        }
    }
}
