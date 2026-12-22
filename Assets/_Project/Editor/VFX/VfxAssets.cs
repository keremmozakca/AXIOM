// Assets and particle recipes for the VFX (used by VfxSetupTool, setup step 21).
//   Textures (Art/VFX/Textures, generated once as PNG): a soft dot (dust, sparks, motes), a thin ring (sound rings)
//   and a beam strip (the Volta arc).
//   Materials (Art/VFX): URP Particles/Unlit, additive for light (rings, sparks, arc, motes) and alpha-blended for dust.
//   Recipes: each Build* method configures one ParticleSystem. One-shot systems never play on awake; the pool or the
//   Volta arc plays them. They use Hierarchy scaling, so VfxPool can make a ring or a spark burst bigger.
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Axiom.EditorTools
{
    public static class VfxAssets
    {
        private const string Folder = "Assets/_Project/Art/VFX";
        private const string TextureFolder = Folder + "/Textures";

        public static readonly Color RingColor = new Color(0.75f, 0.9f, 1f, 0.85f);
        public static readonly Color SparkHot = new Color(1f, 0.95f, 0.7f);
        public static readonly Color SparkWarm = new Color(1f, 0.55f, 0.15f);
        public static readonly Color VoltaWhite = new Color(0.85f, 0.95f, 1f);

        public static Material Ring => Mat("M_VFX_Ring", Tex("T_VFX_Ring", RingPixel), true);
        public static Material Spark => Mat("M_VFX_Spark", Tex("T_VFX_SoftDot", DotPixel), true);
        public static Material Dust => Mat("M_VFX_Dust", Tex("T_VFX_SoftDot", DotPixel), false);
        public static Material Beam => Mat("M_VFX_Beam", Tex("T_VFX_Beam", BeamPixel), true);

        // --- recipes -------------------------------------------------------------------------------------------

        // Three flat rings that grow from the noise to its full hearing radius (diameter = 2 x radius) and fade out.
        public static ParticleSystem SoundRing(Transform parent, string name, float radius)
        {
            ParticleSystem ps = New(parent, name, Ring, out ParticleSystemRenderer renderer);
            var main = ps.main;
            main.duration = 1f;
            main.startLifetime = 1.1f;
            main.startSpeed = 0f;
            main.startSize = radius * 2f;
            main.startColor = RingColor;
            main.maxParticles = 4;
            ps.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1), new ParticleSystem.Burst(0.18f, 1), new ParticleSystem.Burst(0.36f, 1) });
            var shape = ps.shape;
            shape.enabled = false;
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.05f, 0f, 2.5f), new Keyframe(1f, 1f)));
            Fade(ps, Color.white, Color.white, 0f, 1f);
            renderer.renderMode = ParticleSystemRenderMode.HorizontalBillboard;
            return ps;
        }

        // A puff of grey-brown dust thrown up and out, slowing down, growing and fading (takedowns, landings, impacts).
        public static ParticleSystem DustPuff(Transform parent, string name)
        {
            ParticleSystem ps = New(parent, name, Dust, out _);
            var main = ps.main;
            main.duration = 0.5f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.2f, 2.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.6f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new Color(0.36f, 0.33f, 0.29f, 0.45f);
            main.gravityModifier = -0.02f;
            main.maxParticles = 30;
            ps.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 14) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.3f;
            shape.rotation = new Vector3(-90f, 0f, 0f); // the half sphere opens upwards
            var drag = ps.limitVelocityOverLifetime;
            drag.enabled = true;
            drag.limit = 20f;
            drag.drag = 2f;
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.6f));
            var spin = ps.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-0.6f, 0.6f);
            Fade(ps, Color.white, Color.white, 0.15f, 1f);
            return ps;
        }

        // A burst of hot sparks that fly out, fall and bounce off the level (machinery, the Volta strike).
        public static ParticleSystem SparkBurst(Transform parent, string name, Color hot, Color cool, int count = 30)
        {
            ParticleSystem ps = New(parent, name, Spark, out ParticleSystemRenderer renderer);
            var main = ps.main;
            main.duration = 0.3f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.06f);
            main.startColor = new ParticleSystem.MinMaxGradient(hot, cool);
            main.gravityModifier = 1.2f;
            main.maxParticles = count * 2;
            ps.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f;
            Collide(ps);
            Fade(ps, Color.white, cool, 0f, 1f);
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.04f;
            renderer.lengthScale = 1.5f;
            return ps;
        }

        // The flash at the muzzle of a pistol: a few short tongues of fire forwards (+Z) and a glow around them.
        public static ParticleSystem MuzzleFlash(Transform parent, string name)
        {
            ParticleSystem ps = SparkBurst(parent, name, SparkHot, SparkWarm, 9);
            var main = ps.main;
            main.duration = 0.1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.04f, 0.09f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 4.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.12f);
            main.gravityModifier = 0f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 14f;
            shape.radius = 0.012f;
            var collision = ps.collision;
            collision.enabled = false;
            return ps;
        }

        // Endless crackle at the top of a Tesla coil: every 0.5 s, with a 60 % chance, a few blue-white sparks.
        public static ParticleSystem CoilCrackle(Transform parent, string name)
        {
            ParticleSystem ps = SparkBurst(parent, name, VoltaWhite, new Color(0.35f, 0.6f, 1f), 10);
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = true;
            main.duration = 1f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 3f);
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            main.gravityModifier = 0.6f;
            var burst = new ParticleSystem.Burst(0f, 4, 10, 0, 0.5f) { probability = 0.6f }; // 0 cycles = forever
            ps.emission.SetBursts(new[] { burst });
            var shape = ps.shape;
            shape.radius = 0.35f;
            var collision = ps.collision;
            collision.enabled = false;
            return ps;
        }

        // Slow warm motes drifting in a desk lamp's pool of light (GDD: light islands in the dark Library).
        public static ParticleSystem Motes(Transform parent, string name, Vector3 area)
        {
            ParticleSystem ps = New(parent, name, Spark, out _);
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = true;
            main.prewarm = true;
            main.duration = 8f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.06f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.035f);
            main.startColor = new Color(1f, 0.85f, 0.6f, 0.35f);
            main.maxParticles = 60;
            var emission = ps.emission;
            emission.rateOverTime = 5f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = area;
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.06f;
            noise.frequency = 0.3f;
            Fade(ps, Color.white, Color.white, 0.25f, 0.75f);
            return ps;
        }

        // --- helpers -------------------------------------------------------------------------------------------

        private static ParticleSystem New(Transform parent, string name, Material material, out ParticleSystemRenderer renderer)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return ps;
        }

        // Alpha fades in until fadeInEnd, holds, and fades out from fadeOutStart; colour goes from `from` to `to`.
        private static void Fade(ParticleSystem ps, Color from, Color to, float fadeInEnd, float fadeOutStart)
        {
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            var alphas = fadeInEnd > 0f
                ? new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, fadeInEnd), new GradientAlphaKey(1f, Mathf.Min(fadeOutStart, 0.99f)), new GradientAlphaKey(0f, 1f) }
                : new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) };
            g.SetKeys(new[] { new GradientColorKey(from, 0f), new GradientColorKey(to, 1f) }, alphas);
            col.color = g;
        }

        private static void Collide(ParticleSystem ps)
        {
            var collision = ps.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.quality = ParticleSystemCollisionQuality.Low;
            collision.collidesWith = LayerMask.GetMask("Environment");
            collision.dampen = 0.4f;
            collision.bounce = 0.3f;
            collision.lifetimeLoss = 0.2f;
        }

        internal static Material Mat(string name, Texture2D texture, bool additive)
        {
            string path = $"{Folder}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetTexture("_BaseMap", texture);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", additive ? 2f : 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            mat.SetFloat("_DstBlendAlpha", (float)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            mat.SetFloat("_ZWrite", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        // Generates a 64x64 white texture whose alpha comes from `alpha(u, v)` (u, v in -1..1), once.
        internal static Texture2D Tex(string name, System.Func<float, float, float> alpha)
        {
            string path = $"{TextureFolder}/{name}.png";
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null) return existing;
            Directory.CreateDirectory(TextureFolder);
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size * 2f - 1f, v = (y + 0.5f) / size * 2f - 1f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(alpha(u, v))));
            }
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static float DotPixel(float u, float v) => Mathf.Exp(-(u * u + v * v) * 4f) * Edge(u, v);
        private static float RingPixel(float u, float v)
        {
            float d = Mathf.Sqrt(u * u + v * v);
            return Mathf.Exp(-Mathf.Pow((d - 0.88f) / 0.06f, 2f)) + 0.12f * Mathf.Exp(-Mathf.Pow((d - 0.75f) / 0.15f, 2f));
        }
        private static float BeamPixel(float u, float v) => Mathf.Exp(-v * v * 9f) + 0.6f * Mathf.Exp(-v * v * 60f);
        private static float Edge(float u, float v) => Mathf.Clamp01((1f - Mathf.Sqrt(u * u + v * v)) * 8f);
    }
}
