// Zone 1c — the old open-air theatre west of the main block (REDESIGN_PLAN §5.1). R1 greybox from boxes and kit
// columns; the T1–T3 models of R2 dress it later. A Greek-style bowl sunk 4 m into the hill, facing west to the
// forest: the orchestra floor (y -4) in a 28 x 28 m square around Centre, eight stone tiers (0.5 m each) on the east
// half-circle rising to the ground (y 0), an aisle ramp on the east axis, a stage with a column screen on the west.
// The player arrives on the ground (y 0) from the main block's west door and walks round the rim to the Courtyard's
// west gate. The tiers are too high to climb (like Lecture Hall A); NPCs use the aisle.
// Positions are local to the zone root (= world). The ground around the bowl is built by AcademyGreyboxTool.
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class TheatreBuilder
    {
        public const string RootName = "Zone1c_Theatre";
        public static readonly Vector3 Centre = new Vector3(-58f, 0f, 13f);
        public const float FloorY = -4f, Half = 14f; // bowl depth and half size
        private const int Tiers = 8;
        private const float TierRise = 0.5f, InnerRadius = 6f, AisleHalfWidth = 1.2f;

        public static void Build(Transform level) => BuildGeometry(Group(level, RootName));

        public static void BuildGeometry(Transform zone)
        {
            Transform geo = Group(zone, "Geometry");
            PlaceMarkers(Group(zone, "Markers")); // moved in place on every run, so references survive
            Vector3 c = Centre;
            Floor(geo, "Orchestra", new Vector3(c.x, FloorY - 0.5f, c.z), new Vector3(Half * 2f, 1f, Half * 2f), "Marble");
            BuildTiers(geo);
            BuildCornerFill(geo);
            BuildAisle(geo);
            BuildStage(geo);
            BuildGarden(GreyboxKit.Group(geo, "Garden"));
            // Retaining walls of the west half (the tiers close the east half).
            Box(geo, "Retaining_W", new Vector3(c.x - Half, FloorY * 0.5f, c.z), new Vector3(1f, -FloorY, Half * 2f), "Stone");
            Box(geo, "Retaining_S", new Vector3(c.x - Half * 0.5f, FloorY * 0.5f, c.z - Half), new Vector3(Half, -FloorY, 1f), "Stone");
            Box(geo, "Retaining_N", new Vector3(c.x - Half * 0.5f, FloorY * 0.5f, c.z + Half), new Vector3(Half, -FloorY, 1f), "Stone");
        }

        // Each tier is a ring 1 m deep, cut into short straight blocks along the half-circle, with a gap for the aisle.
        private static void BuildTiers(Transform geo)
        {
            for (int i = 0; i < Tiers; i++)
            {
                float inner = InnerRadius + i, mid = inner + 0.5f, top = FloorY + TierRise * (i + 1);
                float gap = Mathf.Asin(AisleHalfWidth / inner) * Mathf.Rad2Deg;
                foreach (float sign in new[] { -1f, 1f })
                {
                    float from = gap, to = 90f;
                    int pieces = Mathf.CeilToInt((to - from) / 12f);
                    float step = (to - from) / pieces;
                    for (int p = 0; p < pieces; p++)
                    {
                        float angle = (from + step * (p + 0.5f)) * sign; // 0 = east axis, +/-90 = the stage line
                        float rad = angle * Mathf.Deg2Rad;
                        var position = new Vector3(Centre.x + Mathf.Cos(rad) * mid, (FloorY + top) * 0.5f, Centre.z + Mathf.Sin(rad) * mid);
                        float length = 2f * mid * Mathf.Sin(step * 0.5f * Mathf.Deg2Rad) + 0.15f;
                        GameObject tier = Box(geo, $"Tier{i}_{(sign < 0 ? "S" : "N")}{p}", position, new Vector3(1f, top - FloorY, length), "Stone",
                            Quaternion.Euler(0f, -angle, 0f));
                        tier.GetComponent<MeshRenderer>().enabled = false; // collider only: Theatre_Tiers is the look
                    }
                }
            }
            // R2: the same tiers as smooth stone and marble arcs (one mesh, aisle slot on the east axis).
            Module(geo, "Theatre_Tiers", new Vector3(Centre.x, FloorY, Centre.z), 0f, null, "Theatre_Tiers");
        }

        // The square's east corners outside the outer tier: solid ground up to y 0, in 2 m cells.
        private static void BuildCornerFill(Transform geo)
        {
            float outer = InnerRadius + Tiers;
            for (float x = Centre.x + 1f; x < Centre.x + Half; x += 2f)
            for (float z = Centre.z - Half + 1f; z < Centre.z + Half; z += 2f)
            {
                float dx = x - Centre.x, dz = z - Centre.z;
                if (Mathf.Sqrt(dx * dx + dz * dz) < outer + 0.6f) continue;
                Box(geo, $"Fill_{x:0}_{z:0}", new Vector3(x, FloorY * 0.5f, z), new Vector3(2f, -FloorY, 2f), "Stone");
            }
        }

        // The aisle on the east axis, from the orchestra up to the rim: walkable, 4 m over 8 m (26.6 degrees).
        private static void BuildAisle(Transform geo)
        {
            float length = Mathf.Sqrt(Tiers * Tiers + FloorY * FloorY);
            float angle = Mathf.Atan2(-FloorY, Tiers) * Mathf.Rad2Deg;
            var position = new Vector3(Centre.x + InnerRadius + Tiers * 0.5f, FloorY * 0.5f - 0.15f, Centre.z);
            Box(geo, "Aisle_Ramp", position, new Vector3(length, 0.3f, AisleHalfWidth * 2f), "Stone",
                Quaternion.Euler(0f, 0f, angle), walkable: true);
        }

        // R4: the forest reaches over the wall: trees, bushes, rocks and grass on the garden north, south and west of the
        // bowl. Trunks are cover; the paved paths (x > -44) and the guard's route round the bowl stay free.
        private static void BuildGarden(Transform group)
        {
            (string model, float x, float z, float scale)[] trees =
            {
                ("Tree_Oak_A", -70.5f, 42.5f, 1f), ("Tree_Pine_B", -63f, 45f, 1.05f), ("Tree_Oak_B", -56.5f, 40.5f, 1.05f), ("Tree_Pine_A", -48.5f, 44.8f, 1f),
                ("Tree_Oak_B", -71f, -10.5f, 1.1f), ("Tree_Pine_A", -64f, -12.8f, 0.95f), ("Tree_Oak_A", -55f, -9.5f, 0.9f), ("Tree_Pine_B", -47f, -12.5f, 1f),
            };
            for (int i = 0; i < trees.Length; i++)
                LandscapeKitBuilder.Planted(group, trees[i].model, new Vector3(trees[i].x, 0f, trees[i].z), i * 77f, trees[i].scale, 0.8f);
            LandscapeKitBuilder.Planted(group, "Rock_A", new Vector3(-59.5f, 0f, 36.5f), 40f, 0.8f, 1.8f);
            LandscapeKitBuilder.Planted(group, "Rock_C", new Vector3(-50f, 0f, -6.2f), 200f, 0.7f, 2f);

            var random = new System.Random(77);
            for (int i = 0; i < 90; i++) // small plants without colliders, thicker towards the outer wall
            {
                float x = -75f + 30f * (float)random.NextDouble(), t = (float)random.NextDouble();
                float z = i % 3 == 0 ? Mathf.Lerp(-1f, 27f, t) : i % 2 == 0 ? 47.2f - 17f * t * t : -15.2f + 12f * t * t;
                if (i % 3 == 0) x = -75.2f + 2.4f * (float)random.NextDouble();
                LandscapeKitBuilder.Place(group, random.NextDouble() < 0.25 ? "Bush" : "Grass_Tuft", new Vector3(x, 0f, z),
                    360f * (float)random.NextDouble(), 0.7f + 0.7f * (float)random.NextDouble());
            }
        }

        // A low stage on the west side with a screen of six columns carrying a lintel, open to the forest behind.
        private static void BuildStage(Transform geo)
        {
            float x = Centre.x - 8f;
            Box(geo, "Stage", new Vector3(x, FloorY + 0.5f, Centre.z), new Vector3(4f, 1f, 16f), "Planks");
            for (int i = 0; i < 6; i++)
                Module(geo, "Column_4m", new Vector3(x - 2.5f, FloorY, Centre.z - 6.5f + i * 2.6f), 0f, null, $"Screen_Column{i}");
            // R2: a marble entablature over the six columns (two 8 m pieces) and two broken columns at the ends.
            foreach (float dz in new[] { -4f, 4f })
                Module(geo, "Entablature_8m", new Vector3(x - 2.5f, FloorY + 4f, Centre.z + dz), 90f, null, $"Screen_Entablature_{dz:0}");
            Module(geo, "Column_Broken", new Vector3(x - 2.5f, FloorY, Centre.z - 9.1f), 200f, null, "Screen_BrokenColumn_S");
            Module(geo, "Column_Broken", new Vector3(x - 2.5f, FloorY, Centre.z + 9.1f), 20f, null, "Screen_BrokenColumn_N");
        }

        private static void PlaceMarkers(Transform markers)
        {
            Transform route = Group(markers, "PatrolRoute_Theatre");
            Vector3[] points =
            {
                new Vector3(-40f, 0f, 30f), new Vector3(-42f, 0f, 13f), new Vector3(-54f, FloorY, 13f), new Vector3(-42f, 0f, 13f),
            };
            for (int i = 0; i < points.Length; i++) Marker(route, $"Waypoint_{i}", points[i], 0f, MarkerColor.Yellow);
        }
    }
}
