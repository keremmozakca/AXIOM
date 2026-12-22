// The shape of the land round the Academy (REDESIGN_PLAN §2, §5.4, §5.5): one height function used by the terrain mesh,
// the forest and the city, so everything stands on the same ground.
//   The Academy sits on a hilltop (y = 0). West, north and south the wooded slope falls about 13 m over 110 m, with
//   2-3 m waves. East it drops to a valley at -17 m and climbs again on the far side, so the city's lit windows show
//   above the Courtyard's low wall (a city only down in the valley would be hidden behind it).
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class LandscapeShape
    {
        // Ground floors of the Academy (x min, z min, x max, z max), out to the low walls: no land inside them.
        private static readonly Vector4[] Plateau =
        {
            new Vector4(-76f, -16f, -32f, 48f),        // open-air theatre and its paths
            new Vector4(-32.5f, -12.5f, 32.5f, 26.5f), // main block
            new Vector4(-32.5f, 26f, -20.25f, 48f),    // west path
            new Vector4(-20.25f, 26f, 44.25f, 56.5f),  // Courtyard
            new Vector4(-16.5f, 56f, 28.25f, 133.25f), // Library, Laboratory, Service Walk
        };

        // Metres to the nearest edge of the hilltop: positive outside, negative inside.
        public static float Distance(float x, float z)
        {
            float best = float.MaxValue;
            foreach (Vector4 r in Plateau)
            {
                float dx = Mathf.Max(r.x - x, x - r.z), dz = Mathf.Max(r.y - z, z - r.w);
                float d = dx > 0f && dz > 0f ? Mathf.Sqrt(dx * dx + dz * dz) : Mathf.Max(dx, dz);
                best = Mathf.Min(best, d);
            }
            return best;
        }

        public static float Height(float x, float z)
        {
            float d = Distance(x, z);
            if (d <= 0f) return -1.2f; // under the 1 m floor slabs
            float waves = (Mathf.PerlinNoise(x * 0.028f + 40f, z * 0.028f + 40f) - 0.5f) * 5f +
                          (Mathf.PerlinNoise(x * 0.09f + 7f, z * 0.09f + 7f) - 0.5f) * 1.3f;
            float near = Mathf.SmoothStep(0f, 1f, d / 14f);
            float forest = -0.35f - 13f * Mathf.SmoothStep(0f, 1f, d / 110f) + waves * near;
            float city = -0.35f - 16.6f * Mathf.SmoothStep(0f, 1f, d / 32f) + waves * 0.15f * near
                         + 30f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(88f, 225f, x));
            return Mathf.Lerp(forest, city, EastSide(x));
        }

        // 0 = wooded side, 1 = city side.
        public static float EastSide(float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(24f, 48f, x));
    }
}
