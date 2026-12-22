// Zone 5 — the Clock Tower, a free-standing tower in the east part of the Courtyard (REDESIGN_PLAN §5.2). The finale.
// The zone root sits at Offset, so every position below is local to the tower: the entrance door is in its own
// south wall at local (4, 0, 133.25) = world Entrance. Positions used outside the zone go through W().
//   Interior x -4..12, z 133.5..149.5, an open atrium 12 m tall. Two galleries run round the walls:
//     First gallery (y 4)  : north band and east band. The HELIOS plans lie on a table on the north band.
//     Clock gallery (y 8)  : north band, under the backlit clock face; the radio console stands here.
//   Stairs (kit flights of 2 m with a landing, 2.5 m wide): A ground -> first gallery along the west wall,
//   B first -> clock gallery along the east wall, C clock gallery -> roof along the west wall (going south).
//   Roof (y 12): parapet railings, a small belfry, the escape point in the north-east corner.
// The tower has four walls of its own now (it used to share the capacitor hall's north wall).
using Unity.AI.Navigation;
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class TowerBuilder
    {
        public const string RootName = "Zone5_Tower";
        public const float Gallery1 = 4f, Gallery2 = 8f, RoofHeight = 12f;
        private const float StairWidth = 2.5f;

        // Local (old) tower coordinates x -4..12, z 133.5..149.5 -> world x 24..40, z 36..52.
        public static readonly Vector3 Offset = new Vector3(28f, 0f, -97.5f);
        public static readonly Vector3 EntranceLocal = new Vector3(4f, 0f, 133.25f);
        public static Vector3 Entrance => W(EntranceLocal);

        // Tower-local position -> world position (for lights, sounds, teleports and checks built outside the zone).
        public static Vector3 W(Vector3 local) => local + Offset;

        public static void Build(Transform level) => BuildGeometry(Group(level, RootName));

        public static void BuildGeometry(Transform zone)
        {
            zone.localPosition = Offset;
            Transform geo = Group(zone, "Geometry");
            BuildShell(geo);
            BuildGalleries(geo);
            Flight(geo, "A", -2.5f, 0f, 134.5f, false);
            Flight(geo, "B", 10.5f, Gallery1, 134.5f, false);
            Flight(geo, "C", -2.5f, Gallery2, 144.5f, true);
            BuildRoof(geo);
            PlaceMarkers(Group(zone, "Markers")); // markers are moved in place, so routes keep their references
        }

        private static void BuildShell(Transform geo)
        {
            Floor(geo, "Floor_Tower", new Vector3(4f, -0.5f, 141.6f), new Vector3(16.5f, 1f, 16.5f), "Stone");
            string[] courses = { "Wall_Brick_4m", "Wall_Brick_4m", "Wall_Window_4m" }; // R2: brick body, stone top course
            for (int c = 0; c < 3; c++)
            {
                Vector3 up = Vector3.up * (4f * c);
                WallRun(geo, $"Wall_W_{c}", new Vector3(-4.25f, 0f, 133.5f) + up, new Vector3(-4.25f, 0f, 149.5f) + up, All(courses[c]));
                WallRun(geo, $"Wall_E_{c}", new Vector3(12.25f, 0f, 133.5f) + up, new Vector3(12.25f, 0f, 149.5f) + up, All(courses[c]));
                WallRun(geo, $"Wall_N_{c}", new Vector3(-4f, 0f, 149.75f) + up, new Vector3(12f, 0f, 149.75f) + up, All(courses[c]));
                foreach (float x in new[] { -4.25f, 12.25f })
                foreach (float z in new[] { 133.25f, 149.75f })
                    Module(geo, "Pillar_4m", new Vector3(x, 4f * c, z), 0f);
            }
            // South wall with the entrance (the door itself is a ZoneGate, built by the gameplay step).
            WallRun(geo, "Wall_S_0_W", new Vector3(-4f, 0f, EntranceLocal.z), new Vector3(2f, 0f, EntranceLocal.z), All("Wall_Brick_4m"));
            Module(geo, "Wall_Door_4m", EntranceLocal, 0f, null, "Wall_S_0_Door");
            WallRun(geo, "Wall_S_0_E", new Vector3(6f, 0f, EntranceLocal.z), new Vector3(12f, 0f, EntranceLocal.z), All("Wall_Brick_4m"));
            WallRun(geo, "Wall_S_1", new Vector3(-4f, 4f, EntranceLocal.z), new Vector3(12f, 4f, EntranceLocal.z), All("Wall_Brick_4m"));
            BuildClockFaces(geo);
            WallRun(geo, "Wall_S_2", new Vector3(-4f, 8f, EntranceLocal.z), new Vector3(12f, 8f, EntranceLocal.z), All("Wall_Window_4m"));
        }

        // First gallery: north band + east band (walkway beside flight B). Clock gallery: north band.
        private static void BuildGalleries(Transform geo)
        {
            Floor(geo, "Gallery1_N", new Vector3(4f, Gallery1 - 0.25f, 147f), new Vector3(16f, 0.5f, 5f), "Planks");
            Floor(geo, "Gallery1_E", new Vector3(9.5f, Gallery1 - 0.25f, 139f), new Vector3(5f, 0.5f, 11f), "Planks");
            WallRun(geo, "Gallery1_Railing_N", new Vector3(-1.25f, Gallery1, 144.5f), new Vector3(7f, Gallery1, 144.5f), All("Railing_4m"));
            WallRun(geo, "Gallery1_Railing_E", new Vector3(7f, Gallery1, 134f), new Vector3(7f, Gallery1, 144.5f), All("Railing_4m"));
            foreach (Vector3 p in new[] { new Vector3(7f, 0f, 136.5f), new Vector3(7f, 0f, 140.5f), new Vector3(7f, 0f, 144.5f), new Vector3(2.5f, 0f, 144.5f) })
                Module(geo, "Column_4m", p, 0f, null, $"Gallery1_Column_{p.x:0}_{p.z:0}");

            Floor(geo, "Gallery2_N", new Vector3(4f, Gallery2 - 0.25f, 147f), new Vector3(16f, 0.5f, 5f), "Planks");
            WallRun(geo, "Gallery2_Railing_N", new Vector3(-1.25f, Gallery2, 144.5f), new Vector3(9.25f, Gallery2, 144.5f), All("Railing_4m"));
        }

        // Two 2 m flights with a landing between them, rising 4 m. `south` = climbing towards -Z (yaw 180).
        // The landing and the block under the upper flight are walkable (a not-walkable block whose top meets a
        // flight would cut the NavMesh, see the Library stairs).
        private static void Flight(Transform geo, string name, float x, float bottom, float startZ, bool south)
        {
            float dir = south ? -1f : 1f;
            float yaw = south ? 180f : 0f;
            var wide = new Vector3(StairWidth / 2f, 1f, 1f);
            Walkable(Module(geo, "Stairs_2m_Stone", new Vector3(x, bottom, startZ), yaw, wide, $"Stairs_{name}_Lower"));
            Floor(geo, $"Stairs_{name}_Landing", new Vector3(x, bottom + 1f, startZ + dir * 5f), new Vector3(StairWidth, 2f, 2f), "Stone");
            Floor(geo, $"Stairs_{name}_Base", new Vector3(x, bottom + 1f, startZ + dir * 8f), new Vector3(StairWidth, 2f, 4f), "Stone");
            Walkable(Module(geo, "Stairs_2m_Stone", new Vector3(x, bottom + 2f, startZ + dir * 6f), yaw, wide, $"Stairs_{name}_Upper"));
        }

        // The roof deck is also the atrium's ceiling; it leaves a hole over flight C, which arrives at its south end.
        private static void BuildRoof(Transform geo)
        {
            float y = RoofHeight - 0.25f;
            Floor(geo, "Roof_Deck", new Vector3(5.375f, y, 141.5f), new Vector3(13.25f, 0.5f, 16f), "Stone");
            Floor(geo, "Roof_Deck_NW", new Vector3(-2.625f, y, 147f), new Vector3(2.75f, 0.5f, 5f), "Stone");
            Floor(geo, "Roof_Deck_StairTop", new Vector3(-2.625f, y, 134f), new Vector3(2.75f, 0.5f, 1f), "Stone");
            float r = RoofHeight;
            WallRun(geo, "Parapet_W", new Vector3(-4.25f, r, 133.5f), new Vector3(-4.25f, r, 149.5f), All("Fence_Iron_4m"));
            WallRun(geo, "Parapet_E", new Vector3(12.25f, r, 133.5f), new Vector3(12.25f, r, 149.5f), All("Fence_Iron_4m"));
            WallRun(geo, "Parapet_N", new Vector3(-4f, r, 149.75f), new Vector3(12f, r, 149.75f), All("Fence_Iron_4m"));
            WallRun(geo, "Parapet_S", new Vector3(-4f, r, 133.4f), new Vector3(12f, r, 133.4f), All("Fence_Iron_4m"));

            // Belfry (R2): a small brick belfry with open arches and a copper spire, the alarm bell inside. Scaled to
            // 0.55 so the roof keeps a walkway all round (the escape is in the north-east corner).
            const float belfry = 0.55f;
            Module(geo, "Belfry_Spire", new Vector3(4f, r, 141.5f), 0f, Vector3.one * belfry, "Belfry");
            PropKit.Dress(Box(geo, "Belfry_Bell", new Vector3(4f, r + 1.3f, 141.5f), new Vector3(1.2f, 1.4f, 1.2f), "Concordat"), "PROP_Bell");
            Box(geo, "Belfry_Beam", new Vector3(4f, r + 2.2f, 141.5f), new Vector3(4.6f, 0.2f, 0.2f), "Wood");
        }

        // A clock on each face of the top course (y 8..12), just proud of the wall; the hands turn (ClockHands).
        private static void BuildClockFaces(Transform geo)
        {
            const float out_ = 0.45f, y = 8f, cx = 4f, cz = 141.5f;
            (string side, Vector3 position, float yaw)[] faces =
            {
                ("S", new Vector3(cx, y, 133.25f - out_), 0f), ("N", new Vector3(cx, y, 149.75f + out_), 180f),
                ("W", new Vector3(-4.25f - out_, y, cz), 90f), ("E", new Vector3(12.25f + out_, y, cz), -90f),
            };
            foreach (var (side, position, yaw) in faces)
            {
                GameObject clock = Module(geo, "ClockFace_4m", position, yaw, null, $"Clock_{side}");
                Transform hour = clock.transform.Find("HAND_Hour"), minute = clock.transform.Find("HAND_Minute");
                if (hour == null || minute == null) continue;
                EditorAssetUtils.Wire(clock.AddComponent<Axiom.World.ClockHands>(), ("hourHand", hour), ("minuteHand", minute));
            }
        }

        private static void Walkable(GameObject module) => Object.DestroyImmediate(module.GetComponent<NavMeshModifier>());

        private static void PlaceMarkers(Transform markers)
        {
            Marker(markers, "Checkpoint_Tower", new Vector3(4f, 0f, 136f), 0f, MarkerColor.Green);
            Marker(markers, "EscapePoint", new Vector3(10.5f, RoofHeight, 147.8f), 45f, MarkerColor.Green);
            // Ground guard: round the atrium, away from the entrance. Gallery guard: the first gallery.
            Route(markers, "PatrolRoute_TowerGround", new Vector3(5.5f, 0f, 147.5f), new Vector3(0.5f, 0f, 147.5f),
                new Vector3(0.5f, 0f, 141f), new Vector3(5.5f, 0f, 141f));
            Route(markers, "PatrolRoute_TowerGallery", new Vector3(8f, Gallery1, 146.5f), new Vector3(0f, Gallery1, 147f),
                new Vector3(8f, Gallery1, 146.5f), new Vector3(8f, Gallery1, 135.5f));
            // Where the general alarm sends the guards: all over the tower, up to the roof.
            Route(markers, "AlarmRallyPoints", new Vector3(4f, 0f, 139f), new Vector3(1f, 0f, 146f), new Vector3(6f, 0f, 146f),
                new Vector3(4f, Gallery1, 147f), new Vector3(8f, Gallery1, 140f), new Vector3(4f, Gallery2, 146f),
                new Vector3(0f, Gallery2, 147f), new Vector3(8f, RoofHeight, 137f));
        }

        private static void Route(Transform markers, string name, params Vector3[] points)
        {
            Transform route = Group(markers, name);
            for (int i = 0; i < points.Length; i++) Marker(route, $"Waypoint_{i}", points[i], 0f, MarkerColor.Yellow);
        }
    }
}
