// Zone 1 — Amphitheatre (prologue, sunset). A lecture hall dug 2.5 m into the ground:
//   stage and blackboard at the south end (y = -2.5), five seating tiers rising north (0.5 m each, too high
//   to step up, so everyone uses the three aisle ramps), and a back walkway at ground level (y = 0) whose
//   door opens straight into the Courtyard. Windows in the west wall let the sunset light in later.
// Interior: x -12..12, z 0..20, ceiling at y = 6. All positions are local to the zone root.
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;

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

        public static void Build(Transform level)
        {
            Transform zone = Group(level, RootName);
            Transform geo = Group(zone, "Geometry");
            BuildFloorsAndTiers(geo);
            BuildStage(geo);
            BuildWalls(geo);
            PlaceMarkers(Group(zone, "Markers"));
        }

        private static void BuildFloorsAndTiers(Transform geo)
        {
            Floor(geo, "PitFloor", new Vector3(0f, PitY - 0.5f, 8f), new Vector3(24f, 1f, 16f), Stone);
            Floor(geo, "BackWalkway", new Vector3(0f, PitY * 0.5f, 18f), new Vector3(24f, -PitY, 4f), Stone);

            for (int i = 0; i < TierCount; i++)
            {
                float height = TierRise * (i + 1);
                float top = PitY + height;
                float z = TiersStartZ + TierDepth * (i + 0.5f);
                foreach (float side in new[] { -1f, 1f })
                {
                    string suffix = side < 0 ? "W" : "E";
                    Floor(geo, $"Tier{i}_{suffix}", new Vector3(5.5f * side, PitY + height * 0.5f, z),
                        new Vector3(9f, height, TierDepth), Dark);
                    // Desk at the front edge of the tier; students sit behind it, facing the stage (south).
                    Block(geo, $"Desk{i}_{suffix}", new Vector3(5.5f * side, top + 0.4f, TiersStartZ + TierDepth * i + 0.35f),
                        new Vector3(8.6f, 0.8f, 0.5f), Wood);
                }
            }

            // Three aisle ramps from the stage up to the back walkway (about 14°, walkable for player and NavMesh).
            float rise = -PitY;
            float run = TierDepth * TierCount;
            float angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg;
            float length = Mathf.Sqrt(rise * rise + run * run);
            Ramp(geo, "Aisle_W", new Vector3(-11f, PitY, TiersStartZ), angle, length, 2f, Stone);
            Ramp(geo, "Aisle_Centre", new Vector3(0f, PitY, TiersStartZ), angle, length, 2f, Stone);
            Ramp(geo, "Aisle_E", new Vector3(11f, PitY, TiersStartZ), angle, length, 2f, Stone);
        }

        private static void BuildStage(Transform geo)
        {
            Block(geo, "Lectern", new Vector3(0f, PitY + 0.55f, 3f), new Vector3(1.2f, 1.1f, 0.6f), Wood);
            Block(geo, "DemoTable", new Vector3(-4f, PitY + 0.45f, 3.5f), new Vector3(4f, 0.9f, 1f), Wood);
            Block(geo, "Blackboard", new Vector3(0f, 0.5f, 0.06f), new Vector3(8f, 2.5f, 0.12f), Board);
        }

        private static void BuildWalls(Transform geo)
        {
            const float wallBottom = PitY;
            const float ceiling = 6f;
            float fullHeight = ceiling - wallBottom;
            float midY = (ceiling + wallBottom) * 0.5f;

            Block(geo, "Wall_S", new Vector3(0f, midY, -0.25f), new Vector3(25f, fullHeight, 0.5f), Stone);
            Block(geo, "Wall_E", new Vector3(12.25f, midY, 10f), new Vector3(0.5f, fullHeight, 21f), Stone);

            // West wall with three tall windows (sill 1.5 m, head 4.5 m) at z = 4, 10 and 16.
            Block(geo, "Wall_W_Lower", new Vector3(-12.25f, (wallBottom + 1.5f) * 0.5f, 10f), new Vector3(0.5f, 1.5f - wallBottom, 21f), Stone);
            Block(geo, "Wall_W_Upper", new Vector3(-12.25f, 5.25f, 10f), new Vector3(0.5f, 1.5f, 21f), Stone);
            float[] pierStart = { -0.5f, 5.25f, 11.25f, 17.25f };
            float[] pierEnd = { 2.75f, 8.75f, 14.75f, 20.5f };
            for (int i = 0; i < pierStart.Length; i++)
            {
                float depth = pierEnd[i] - pierStart[i];
                Block(geo, $"Wall_W_Pier{i}", new Vector3(-12.25f, 3f, pierStart[i] + depth * 0.5f), new Vector3(0.5f, 3f, depth), Stone);
            }
            foreach (float z in new[] { 4f, 10f, 16f })
                InvisibleBlock(geo, $"WindowGlass_z{z:0}", new Vector3(-12.25f, 3f, z), new Vector3(0.3f, 3f, 2.5f));

            // North wall at walkway level with the 2.5 m wide door to the Courtyard.
            Block(geo, "Wall_N_Left", new Vector3(-6.875f, 3f, 20.25f), new Vector3(11.25f, 6f, 0.5f), Stone);
            Block(geo, "Wall_N_Right", new Vector3(6.875f, 3f, 20.25f), new Vector3(11.25f, 6f, 0.5f), Stone);
            Block(geo, "Wall_N_Lintel", new Vector3(0f, 4.5f, 20.25f), new Vector3(2.5f, 3f, 0.5f), Stone);
            // Threshold under the door: joins the walkway floor to the Courtyard floor (one connected NavMesh).
            Floor(geo, "DoorThreshold", new Vector3(0f, -0.5f, 20.25f), new Vector3(2.5f, 1f, 0.5f), Stone);

            Block(geo, "Roof", new Vector3(0f, ceiling + 0.25f, 10f), new Vector3(25f, 0.5f, 21f), Dark);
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
