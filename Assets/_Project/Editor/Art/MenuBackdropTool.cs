// Edit-mode tool. Menu: AXIOM/Art/Render Main Menu Backdrop.
// Photographs the open Academy scene for the main menu, from one place, in layers that MenuBackdrop then moves a little
// against each other:
//   BG_Sky  : only the night sky (complete, also behind the city);
//   BG_City : everything farther away than the Academy, clear where the sky was;
//   BG_Near : the Academy itself, clear around it;
//   BG_Lights: only its lit windows and lamps, brighter; the menu makes them flicker.
// The colours come from a normal render with post-processing. The clear parts come from two plain renders, on black and on white:
// where both look the same, something is there. The camera is temporary; the scene is not changed.
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public static class MenuBackdropTool
    {
        private const string Folder = "Assets/_Project/Art/UI/Backdrop/";
        private const int Width = 2048, Height = 1152;
        private const float FieldOfView = 60f;
        private const float AcademyEnds = 72f; // metres from the camera; farther away is the city
        private static readonly Vector3 Eye = new(-17.5f, 13.5f, 54f), Look = new(16f, 12.6f, 31f);

        [MenuItem("AXIOM/Art/Render Main Menu Backdrop")]
        public static void Run()
        {
            Directory.CreateDirectory(Folder);
            var go = new GameObject("BackdropCamera") { hideFlags = HideFlags.HideAndDontSave };
            var camera = go.AddComponent<Camera>();
            if (Camera.main != null) camera.CopyFrom(Camera.main);
            camera.useOcclusionCulling = false;
            camera.fieldOfView = FieldOfView;
            go.transform.SetPositionAndRotation(Eye, Quaternion.LookRotation(Look - Eye));
            var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            camera.targetTexture = target;
            float near = camera.nearClipPlane, far = camera.farClipPlane;
            int everything = camera.cullingMask;
            try
            {
                camera.cullingMask = 0;
                Save("BG_Sky", Shoot(camera, near, far), null);
                camera.cullingMask = everything;
                Save("BG_City", Shoot(camera, AcademyEnds, far), Mask(camera, AcademyEnds, far));
                Color32[] academy = Shoot(camera, near, far);
                byte[] shape = Mask(camera, near, AcademyEnds);
                Save("BG_Near", academy, shape);
                Save("BG_Lights", Array.ConvertAll(academy, Brighter), Lit(academy, shape));
            }
            finally
            {
                RenderTexture.active = null;
                camera.targetTexture = null;
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(target);
            }
            AssetDatabase.Refresh();
            Debug.Log($"[AXIOM] Main menu backdrop rendered to {Folder}");
        }

        private static Color32[] Shoot(Camera camera, float from, float to, Color? plain = null)
        {
            camera.nearClipPlane = from;
            camera.farClipPlane = to;
            camera.clearFlags = plain.HasValue ? CameraClearFlags.SolidColor : CameraClearFlags.Skybox;
            camera.backgroundColor = plain ?? Color.black;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = !plain.HasValue;
            camera.Render();
            RenderTexture.active = camera.targetTexture;
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            Color32[] pixels = image.GetPixels32();
            Object.DestroyImmediate(image);
            return pixels;
        }

        private static byte[] Mask(Camera camera, float from, float to)
        {
            Color32[] black = Shoot(camera, from, to, Color.black), white = Shoot(camera, from, to, Color.white);
            var mask = new byte[black.Length];
            for (int i = 0; i < mask.Length; i++) mask[i] = (byte)(255 - Mathf.Clamp(white[i].g - black[i].g, 0, 255));
            return mask;
        }

        // Warm and bright enough = lamp light.
        private static byte[] Lit(Color32[] pixels, byte[] shape)
        {
            var mask = new byte[pixels.Length];
            for (int i = 0; i < mask.Length; i++)
                mask[i] = (byte)(shape[i] * Mathf.InverseLerp(14f, 38f, pixels[i].r - pixels[i].b) * Mathf.InverseLerp(40f, 72f, pixels[i].r));
            return mask;
        }

        private static Color32 Brighter(Color32 c) =>
            new((byte)Mathf.Min(255f, c.r * 2.3f), (byte)Mathf.Min(255f, c.g * 1.9f), (byte)Mathf.Min(255f, c.b * 1.3f), 255);

        private static void Save(string name, Color32[] pixels, byte[] mask)
        {
            for (int i = 0; i < pixels.Length; i++)
            {
                if (mask != null && mask[i] == 0) pixels[i] = default; // clear parts without colour make small files
                else pixels[i].a = mask != null ? mask[i] : (byte)255;
            }
            var image = new Texture2D(Width, Height, mask != null ? TextureFormat.RGBA32 : TextureFormat.RGB24, false);
            image.SetPixels32(pixels);
            File.WriteAllBytes($"{Folder}{name}.png", image.EncodeToPNG());
            Object.DestroyImmediate(image);
        }
    }
}
