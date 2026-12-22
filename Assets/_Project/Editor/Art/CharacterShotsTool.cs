// Edit-mode tool. Menu: AXIOM/Art/Capture Characters.
// Lines up a temporary copy of every character (the prefabs in Prefabs/Characters, and Lenz, Kessler and his escort from the
// prologue) high above the level, lets their Animators play for a moment and saves pictures of them standing, from
// behind and walking to <project>/Screenshots/LevelShots. Used to review costumes: cloth that tears or skin that
// pokes through shows in the walking pictures. Nothing in the scene is changed.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Axiom.EditorTools
{
    public static class CharacterShotsTool
    {
        private const float Spacing = 1.15f;
        private const int PerRow = 8, Width = 1840, Height = 700;
        private static readonly Vector3 Stage = new Vector3(0f, 400f, 0f);

        [MenuItem("AXIOM/Art/Capture Characters")]
        public static void Run()
        {
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots", "LevelShots"));
            Directory.CreateDirectory(folder);
            List<GameObject> sources = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project/Prefabs/Characters" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid))).OrderBy(p => p.name).ToList();
            GameObject prologue = GameObject.Find("Prologue");
            if (prologue != null)
                foreach (string actor in new[] { "Lenz", "Kessler", "Escort" })
                    if (prologue.transform.Find(actor) is Transform t) sources.Add(t.gameObject);

            bool fog = RenderSettings.fog;
            RenderSettings.fog = false;
            var root = new GameObject("CharacterStage") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                for (int row = 0; row * PerRow < sources.Count; row++)
                {
                    List<GameObject> group = sources.Skip(row * PerRow).Take(PerRow).ToList();
                    foreach ((string pose, float speed, float yaw) in new[] { ("Stand", 0f, 0f), ("Back", 0f, 180f), ("Walk", 1.2f, 40f) })
                    {
                        List<GameObject> actors = LineUp(root.transform, group, speed, yaw);
                        Shoot(Path.Combine(folder, $"30_Characters_{row}_{pose}.png"), group.Count);
                        foreach (GameObject actor in actors) Object.DestroyImmediate(actor);
                    }
                }
            }
            finally
            {
                RenderSettings.fog = fog;
                Object.DestroyImmediate(root);
            }
            Debug.Log($"[AXIOM] Character pictures saved: {string.Join(", ", sources.Select(s => s.name))}");
        }

        private static List<GameObject> LineUp(Transform root, List<GameObject> group, float speed, float yaw)
        {
            var actors = new List<GameObject>();
            for (int i = 0; i < group.Count; i++)
            {
                GameObject actor = Object.Instantiate(group[i], root);
                actor.hideFlags = HideFlags.HideAndDontSave;
                actor.SetActive(true);
                actor.transform.SetPositionAndRotation(Stage + Vector3.right * ((i - (group.Count - 1) * 0.5f) * -Spacing), Quaternion.Euler(0f, yaw, 0f));
                var animator = actor.GetComponentInChildren<Animator>();
                if (animator != null)
                {
                    animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    animator.Rebind();
                    animator.SetFloat("Speed", speed);
                    animator.Update(0f);
                    animator.Update(0.55f + i * 0.13f); // each at another moment of the step
                }
                actors.Add(actor);
            }
            return actors;
        }

        private static void Shoot(string path, int count)
        {
            var go = new GameObject("CharacterCamera") { hideFlags = HideFlags.HideAndDontSave };
            var camera = go.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.24f, 0.26f, 0.32f);
            camera.fieldOfView = 24f;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            go.transform.position = Stage + new Vector3(0f, 1.15f, 2.6f + PerRow * Spacing * 0.92f);
            go.transform.LookAt(Stage + Vector3.up * 0.98f);
            var key = new GameObject("Key") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<Light>();
            key.type = LightType.Directional;
            key.transform.rotation = Quaternion.Euler(35f, 205f, 0f);
            key.intensity = 1.6f;
            var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            camera.targetTexture = target;
            try
            {
                camera.Render();
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                image.Apply();
                File.WriteAllBytes(path, image.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = null;
                camera.targetTexture = null;
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(key.gameObject);
                Object.DestroyImmediate(target);
                Object.DestroyImmediate(image);
            }
        }
    }
}
