// Looking for camera places without writing code. Menu: AXIOM/Art/Capture Scout List.
// Reads Screenshots/scout.txt, one view per line: name; eye x,y,z; look x,y,z; field of view
// and saves each as Screenshots/Scout/<name>.png. Works in edit mode and in Play mode (people then have their poses).
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Axiom.EditorTools
{
    public static class ScoutShotsTool
    {
        private const int Width = 960, Height = 540;

        [MenuItem("AXIOM/Art/Capture Scout List")]
        public static void Run()
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots"));
            string list = Path.Combine(root, "scout.txt"), folder = Path.Combine(root, "Scout");
            if (!File.Exists(list))
            {
                Debug.LogWarning($"[AXIOM] No list of views: {list}");
                return;
            }
            Directory.CreateDirectory(folder);
            var go = new GameObject("ScoutCamera") { hideFlags = HideFlags.HideAndDontSave };
            var camera = go.AddComponent<Camera>();
            if (Camera.main != null) camera.CopyFrom(Camera.main);
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            camera.targetTexture = target;
            int count = 0;
            try
            {
                foreach (string line in File.ReadAllLines(list).Where(l => l.Contains(';')))
                {
                    string[] part = line.Split(';');
                    Vector3 eye = Point(part[1]);
                    go.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(Point(part[2]) - eye));
                    camera.fieldOfView = Number(part[3]);
                    camera.Render();
                    RenderTexture.active = target;
                    image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                    File.WriteAllBytes(Path.Combine(folder, part[0].Trim() + ".png"), image.EncodeToPNG());
                    count++;
                }
            }
            finally
            {
                RenderTexture.active = null;
                camera.targetTexture = null;
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(target);
                Object.DestroyImmediate(image);
            }
            Debug.Log($"[AXIOM] {count} scout shots saved to {folder}");
        }

        private static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        private static Vector3 Point(string text)
        {
            float[] n = text.Split(',').Select(Number).ToArray();
            return new Vector3(n[0], n[1], n[2]);
        }
    }
}
