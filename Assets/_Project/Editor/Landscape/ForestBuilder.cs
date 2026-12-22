// The forest on the west, north and south slopes (REDESIGN_PLAN §5.4), part of setup step 27.
//   Within 34 m of the walls: detailed pines, oaks and a few dead trees with leaf cards, bushes, grass and rocks.
//   Behind them: simple far trees (about 60 triangles) up to 120 m, where fog and night hide the difference.
// Positions come from a fixed random seed and keep a distance to each other, so the forest is the same every time.
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace Axiom.EditorTools
{
    public static class ForestBuilder
    {
        private const int Seed = 4213;
        private const float NearBelt = 34f, FarBelt = 120f, ShadowBelt = 13f;
        private const float MinX = -196f, MaxX = 40f, MinZ = -100f, MaxZ = 204f;

        public static int Build(Transform group)
        {
            var random = new Random(Seed);
            var trees = new List<Vector3>(); // x, z, radius kept free
            int count = 0;
            count += Scatter(random, trees, 6000, 5f, NearBelt, 125, 4.6f, (p, d) =>
            {
                double kind = random.NextDouble();
                string model = kind < 0.3 ? "Tree_Pine_A" : kind < 0.52 ? "Tree_Pine_B" : kind < 0.72 ? "Tree_Oak_A" : kind < 0.88 ? "Tree_Oak_B" : "Tree_Dead";
                LandscapeKitBuilder.Place(group, model, p, Range(random, 0f, 360f), Range(random, 0.85f, 1.25f), d < ShadowBelt);
            });
            count += Scatter(random, trees, 9000, NearBelt, FarBelt, 300, 5.4f, (p, _) =>
                LandscapeKitBuilder.Place(group, random.NextDouble() < 0.68 ? "Tree_Far_Pine" : "Tree_Far_Oak", p, Range(random, 0f, 360f), Range(random, 0.85f, 1.45f)));

            var plants = new List<Vector3>();
            count += Scatter(random, plants, 3000, 1.6f, 20f, 60, 2.6f, (p, _) =>
                LandscapeKitBuilder.Place(group, "Bush", p, Range(random, 0f, 360f), Range(random, 0.8f, 1.5f)));
            count += Scatter(random, plants, 3000, 1.2f, 9f, 90, 1.3f, (p, _) =>
                LandscapeKitBuilder.Place(group, "Grass_Tuft", p, Range(random, 0f, 360f), Range(random, 0.9f, 1.7f)));
            string[] rocks = { "Rock_A", "Rock_B", "Rock_C" };
            count += Scatter(random, plants, 3000, 3f, 40f, 34, 5f, (p, _) =>
                LandscapeKitBuilder.Place(group, rocks[random.Next(3)], p, Range(random, 0f, 360f), Range(random, 0.6f, 1.6f)));
            return count;
        }

        // Tries random points until `wanted` of them lie between the two distances from the walls, on the wooded side and
        // `spacing` metres from the others. Prefers points near the walls (they are the ones the player sees).
        private static int Scatter(Random random, List<Vector3> taken, int tries, float from, float to, int wanted, float spacing,
            System.Action<Vector3, float> place)
        {
            int placed = 0;
            for (int i = 0; i < tries && placed < wanted; i++)
            {
                float x = Range(random, MinX, MaxX), z = Range(random, MinZ, MaxZ);
                float d = LandscapeShape.Distance(x, z);
                if (d < from || d > to || LandscapeShape.EastSide(x) > 0.35f) continue;
                if (random.NextDouble() < 0.45 * (d - from) / (to - from)) continue;
                bool free = true;
                foreach (Vector3 other in taken)
                    if ((other.x - x) * (other.x - x) + (other.y - z) * (other.y - z) < spacing * spacing) { free = false; break; }
                if (!free) continue;
                taken.Add(new Vector3(x, z, spacing));
                place(new Vector3(x, LandscapeShape.Height(x, z) - 0.1f, z), d);
                placed++;
            }
            return placed;
        }

        private static float Range(Random random, float min, float max) => min + (max - min) * (float)random.NextDouble();
    }
}
