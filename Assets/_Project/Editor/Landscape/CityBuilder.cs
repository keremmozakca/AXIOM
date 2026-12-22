// The occupied city in the valley east of the Academy (REDESIGN_PLAN §5.5), part of setup step 27. Scenery only.
//   Six rows of terraces (blocks of four houses, three variants; from the third row on their simple "_Far" models)
//   climb the far slope and face the Academy; a cathedral
//   and two factories with smoking chimneys break the skyline. Windows and street lamps glow (emission, no lights).
//   The Concordat is everywhere: its banners hang on facades and two searchlights sweep the sky (SearchlightSweep).
using Axiom.World;
using UnityEngine;
using Random = System.Random;

namespace Axiom.EditorTools
{
    public static class CityBuilder
    {
        private const int Seed = 1942;
        private const float FacingAcademy = 90f; // the models face -Z; turned to face west

        private static readonly float[] Rows = { 68f, 88f, 109f, 131f, 155f, 180f };
        private static readonly Vector2 Church = new Vector2(112f, 70f);
        private static readonly Vector2[] Factories = { new Vector2(98f, 142f), new Vector2(150f, 8f) };

        public static int Build(Transform group)
        {
            var random = new Random(Seed);
            int count = 3;
            string[] blocks = { "CityBlock_A", "CityBlock_B", "CityBlock_C" };
            for (int row = 0; row < Rows.Length; row++)
            for (float z = -72f + row % 2 * 17f; z < 205f; z += 36.5f)
            {
                float x = Rows[row] + Range(random, -2.5f, 2.5f), at = z + Range(random, -1.5f, 1.5f);
                if (Near(Church, x, at, 27f) || Near(Factories[0], x, at, 29f) || Near(Factories[1], x, at, 29f)) continue;
                GameObject block = Place(group, blocks[random.Next(3)] + (row < 2 ? "" : "_Far"), x, at, FacingAcademy + Range(random, -5f, 5f));
                if (row < 4 && random.NextDouble() < 0.4) HangBanner(block.transform, random.Next(2) == 0 ? -8f : 8f, 11.5f);
                count++;
            }

            GameObject church = Place(group, "Church", Church.x, Church.y, FacingAcademy);
            HangBanner(church.transform, 0f, 19.5f, -6.6f);
            Material smoke = VfxAssets.Mat("M_VFX_ChimneySmoke", (Texture2D)VfxAssets.Dust.GetTexture("_BaseMap"), false);
            foreach (Vector2 at in Factories)
            {
                Transform factory = Place(group, "Factory", at.x, at.y, FacingAcademy).transform;
                HangBanner(factory, -5f, 9f, -9.3f);
                Smoke(factory, "Smoke_1", new Vector3(8.5f, 27.2f, 11.4f), smoke);
                Smoke(factory, "Smoke_2", new Vector3(12f, 23.2f, 11.4f), smoke);
            }
            Searchlight(group, "Searchlight_N", new Vector2(120f, 118f), 24f, 17f);
            Searchlight(group, "Searchlight_S", new Vector2(136f, 28f), 30f, 23f);
            return count;
        }

        private static GameObject Place(Transform group, string model, float x, float z, float yaw) =>
            LandscapeKitBuilder.Place(group, model, new Vector3(x, LandscapeShape.Height(x, z), z), yaw);

        private static bool Near(Vector2 point, float x, float z, float distance) => (new Vector2(x, z) - point).sqrMagnitude < distance * distance;

        // The interior banner model, 2.7 times as big: 3.2 x 8 m, its top at `top` on the facade (local z = `front`).
        private static void HangBanner(Transform building, float x, float top, float front = -5.35f)
        {
            GameObject banner = PropKit.Place(building, "PROP_Banner", new Vector3(x, top - 8.1f, front), 180f);
            if (banner != null) banner.transform.localScale = Vector3.one * 2.7f;
        }

        // A lamp on the ground whose beam leans `lean` degrees from the vertical and circles left and right.
        private static void Searchlight(Transform group, string name, Vector2 at, float lean, float period)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(group, false);
            pivot.localPosition = new Vector3(at.x, LandscapeShape.Height(at.x, at.y) + 4f, at.y);
            pivot.localRotation = Quaternion.Euler(0f, -70f, 0f);
            var sweep = pivot.gameObject.AddComponent<SearchlightSweep>();
            EditorAssetUtils.SetFloat(sweep, "sweepAngle", 85f);
            EditorAssetUtils.SetFloat(sweep, "period", period);
            EditorAssetUtils.SetFloat(sweep, "pitch", 0f);
            GameObject beam = LandscapeKitBuilder.Place(pivot, "SkyBeam", Vector3.zero, 0f);
            if (beam != null) beam.transform.localRotation = Quaternion.Euler(lean, 0f, 0f);
        }

        // Slow grey smoke drifting south-east with the wind; already in the air when the level starts (prewarm).
        private static void Smoke(Transform factory, string name, Vector3 top, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(factory, false);
            go.transform.localPosition = top;
            go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            var system = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.duration = 10f;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = 13f;
            main.startSpeed = 1.5f;
            main.startSize = new ParticleSystem.MinMaxCurve(2.2f, 3.4f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
            main.startColor = new Color(0.16f, 0.17f, 0.22f, 0.5f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 40;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 2.2f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.5f;
            ParticleSystem.VelocityOverLifetimeModule wind = system.velocityOverLifetime;
            wind.enabled = true;
            wind.space = ParticleSystemSimulationSpace.World;
            wind.x = new ParticleSystem.MinMaxCurve(0.7f);
            wind.y = new ParticleSystem.MinMaxCurve(0f);
            wind.z = new ParticleSystem.MinMaxCurve(-0.9f);
            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.5f, 1f, 3f));
            ParticleSystem.ColorOverLifetimeModule fade = system.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        private static float Range(Random random, float min, float max) => min + (max - min) * (float)random.NextDouble();
    }
}
