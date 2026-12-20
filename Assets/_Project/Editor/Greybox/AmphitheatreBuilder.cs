// Zone 1 — Amphitheatre (prologue, sunset). A gothic lecture hall dug 2.5 m into the ground:
//   parquet stage and blackboard at the south end (y = -2.5), five wooden seating tiers rising north (0.5 m each,
//   too high to step up, so everyone uses the three aisle ramps), and a stone back walkway at ground level
//   (y = 0) whose pointed-arch door opens straight into the Courtyard. Plastered walls in two 4 m courses with
//   lancet windows above, under a timber ceiling with beams.
// Interior: x -12..12, z 0..20, ceiling at y = 5.5. All positions are local to the zone root.
// Geometry and markers are separate: the level tool can rebuild the geometry and keep the markers (and with
// them the guard routes and every reference to them).
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class AmphitheatreBuilder
    {
        public const string RootName = "Zone1_Amphitheatre";

        private const float PitY = -2.5f;
        private const float TierRise = 0.5f;
        private const float TierDepth = 2f;
        private const float TiersStartZ = 6f;
        private const int TierCount = 5;
        private const float Ceiling = 5.5f;

        public static void Build(Transform level)
        {
            Transform zone = Group(level, RootName);
            BuildGeometry(zone);
            PlaceMarkers(Group(zone, "Markers"));
        }

        public static void BuildGeometry(Transform zone)
        {
            Transform geo = Group(zone, "Geometry");
            BuildFloorsAndTiers(geo);
            BuildStage(geo);
            BuildWalls(geo);
            BuildCeiling(geo);
        }

        private static void BuildFloorsAndTiers(Transform geo)
        {
            Floor(geo, "PitFloor", new Vector3(0f, PitY - 0.5f, 8f), new Vector3(24f, 1f, 16f), "Parquet");
            Floor(geo, "BackWalkway", new Vector3(0f, PitY * 0.5f, 18f), new Vector3(24f, -PitY, 4f), "Marble");

            for (int i = 0; i < TierCount; i++)
            {
                float height = TierRise * (i + 1);
                float top = PitY + height;
                float z = TiersStartZ + TierDepth * (i + 0.5f);
                foreach (float side in new[] { -1f, 1f })
                {
                    string suffix = side < 0 ? "W" : "E";
                    Floor(geo, $"Tier{i}_{suffix}", new Vector3(5.5f * side, PitY + height * 0.5f, z),
                        new Vector3(9f, height, TierDepth), "Planks");
                    // Desk at the front edge of the tier; students sit behind it, facing the stage (south).
                    PropKit.Dress(Box(geo, $"Desk{i}_{suffix}", new Vector3(5.5f * side, top + 0.4f, TiersStartZ + TierDepth * i + 0.35f),
                        new Vector3(8.6f, 0.8f, 0.5f), "Wood"), "PROP_LectureDesk", 180f); // panelled front towards the stage
                }
            }

            // Three aisle ramps from the stage up to the back walkway (about 14°, walkable for player and NavMesh).
            float rise = -PitY;
            float run = TierDepth * TierCount;
            float angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg;
            float length = Mathf.Sqrt(rise * rise + run * run);
            Ramp(geo, "Aisle_W", new Vector3(-11f, PitY, TiersStartZ), angle, length, 2f, "Marble");
            Ramp(geo, "Aisle_Centre", new Vector3(0f, PitY, TiersStartZ), angle, length, 2f, "Marble");
            Ramp(geo, "Aisle_E", new Vector3(11f, PitY, TiersStartZ), angle, length, 2f, "Marble");
        }

        private static void BuildStage(Transform geo)
        {
            PropKit.Dress(Box(geo, "Lectern", new Vector3(0f, PitY + 0.55f, 3f), new Vector3(1.2f, 1.1f, 0.6f), "Wood"), "PROP_Lectern");
            Box(geo, "DemoTable", new Vector3(-4f, PitY + 0.45f, 3.5f), new Vector3(4f, 0.9f, 1f), "Wood");
            // Board in front of its frame, both in front of the wall's mouldings (they stick out 8 cm).
            bool board = PropKit.Dress(Box(geo, "Blackboard_Frame", new Vector3(0f, 0.5f, 0.05f), new Vector3(8.3f, 2.8f, 0.1f), "Wood"), "PROP_Blackboard") != null;
            GameObject slate = Box(geo, "Blackboard", new Vector3(0f, 0.5f, 0.09f), new Vector3(8f, 2.5f, 0.06f), "Board");
            if (board) PropKit.Hide(slate);
        }

        // Side and south walls stand on the pit floor in two courses (-2.5..1.5 plain, 1.5..5.5 with windows).
        // The north wall stands on the walkway (y = 0) and rises 8 m, so from the Courtyard it reads as the
        // academy's facade, as high as the Courtyard walls.
        private static void BuildWalls(Transform geo)
        {
            const float upper = PitY + 4f;
            WallRun(geo, "Wall_S_Lower", new Vector3(-12f, PitY, -0.25f), new Vector3(12f, PitY, -0.25f), All("Wall_4m_Plaster"));
            WallRun(geo, "Wall_S_Upper", new Vector3(-12f, upper, -0.25f), new Vector3(12f, upper, -0.25f), All("Wall_4m_Plaster"));
            foreach (float x in new[] { -12.25f, 12.25f })
            {
                string side = x < 0 ? "W" : "E";
                WallRun(geo, $"Wall_{side}_Lower", new Vector3(x, PitY, 0f), new Vector3(x, PitY, 20f), All("Wall_4m_Plaster"));
                WallRun(geo, $"Wall_{side}_Upper", new Vector3(x, upper, 0f), new Vector3(x, upper, 20f), All("Wall_Window_4m_Plaster"));
            }

            // North wall: pointed-arch door in the middle (2.4 m), plain stone either side, a second course above.
            Module(geo, "Wall_Door_4m", new Vector3(0f, 0f, 20.25f), 0f, null, "Wall_N_Door");
            WallRun(geo, "Wall_N_Left", new Vector3(-12f, 0f, 20.25f), new Vector3(-2f, 0f, 20.25f), All("Wall_4m"));
            WallRun(geo, "Wall_N_Right", new Vector3(2f, 0f, 20.25f), new Vector3(12f, 0f, 20.25f), All("Wall_4m"));
            WallRun(geo, "Wall_N_Upper", new Vector3(-12f, 4f, 20.25f), new Vector3(12f, 4f, 20.25f), All("Wall_4m"));
            // Threshold under the door: joins the walkway floor to the Courtyard floor (one connected NavMesh).
            Floor(geo, "DoorThreshold", new Vector3(0f, -0.5f, 20.25f), new Vector3(2.5f, 1f, 0.5f), "Stone");

            // Corner piers hide the joints where the walls meet.
            foreach (float x in new[] { -12.25f, 12.25f })
            {
                Module(geo, "Pillar_4m", new Vector3(x, PitY, -0.25f), 0f);
                Module(geo, "Pillar_4m", new Vector3(x, upper, -0.25f), 0f);
                Module(geo, "Pillar_4m", new Vector3(x, PitY, 20.25f), 0f);
                Module(geo, "Pillar_4m", new Vector3(x, upper, 20.25f), 0f);
                Module(geo, "Pillar_4m", new Vector3(x, 4f, 20.25f), 0f);
            }
        }

        // Timber ceiling resting on the wall tops, with five cross beams (clear of the hanging lamps at z 8 and 15).
        private static void BuildCeiling(Transform geo)
        {
            Box(geo, "Ceiling", new Vector3(0f, Ceiling + 0.15f, 10f), new Vector3(25f, 0.3f, 21f), "Wood");
            foreach (float z in new[] { 2f, 6f, 10f, 14f, 18f })
                Box(geo, $"Beam_z{z:0}", new Vector3(0f, Ceiling - 0.2f, z), new Vector3(24f, 0.4f, 0.35f), "Wood");
        }

        private static void PlaceMarkers(Transform markers)
        {
            // Lucian's seat: tier 2 (top y = -1.0), west block, facing the stage.
            Marker(markers, "PlayerSpawn", new Vector3(-5.5f, -1.0f, 11.2f), 180f, MarkerColor.Green);
            Marker(markers, "LecturerSpot_Lenz", new Vector3(0f, PitY, 2f), 0f, MarkerColor.Blue);
            Marker(markers, "KesslerEntry", new Vector3(0f, 0f, 19f), 180f, MarkerColor.Red);
            Marker(markers, "GuardPost_AmphiDoor", new Vector3(1.8f, 0f, 18.8f), 180f, MarkerColor.Red);

            Vector3[] students =
            {
                new Vector3(-8f, -2.0f, 7.2f), new Vector3(4f, -2.0f, 7.2f), new Vector3(-3f, -1.5f, 9.2f),
                new Vector3(3f, -1.0f, 11.2f), new Vector3(-7f, -0.5f, 13.2f), new Vector3(7f, -0.5f, 13.2f),
            };
            for (int i = 0; i < students.Length; i++)
                Marker(markers, $"StudentSpot_{i}", students[i], 180f, MarkerColor.Teal);
        }
    }
}
