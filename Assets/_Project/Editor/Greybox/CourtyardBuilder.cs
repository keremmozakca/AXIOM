// Zone 2 — Courtyard (night). An enclosed 40 x 36 m garden north of the Amphitheatre door:
//   covered arcades on the west and east sides (shadow routes), a central fountain, waist-high hedges
//   (1.2 m: hide while crouching), Concordat sandbags and crates near the locked north gate to the Library,
//   and a searchlight platform. Two patrol loops and two resonator pickups are marked for the AI and gadget steps.
// Interior: x -20..20, z 20.5..56, walls 8 m high. All positions are local to the zone root.
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;

namespace Axiom.EditorTools
{
    public static class CourtyardBuilder
    {
        public const string RootName = "Zone2_Courtyard";
        private const float WallHeight = 8f;

        public static void Build(Transform level)
        {
            Transform zone = Group(level, RootName);
            Transform geo = Group(zone, "Geometry");
            BuildWalls(geo);
            BuildArcades(geo);
            BuildCover(geo);
            PlaceMarkers(Group(zone, "Markers"));
        }

        private static void BuildWalls(Transform geo)
        {
            float y = WallHeight * 0.5f;
            Block(geo, "Wall_W", new Vector3(-20.25f, y, 38.5f), new Vector3(0.5f, WallHeight, 36f), Stone);
            Block(geo, "Wall_E", new Vector3(20.25f, y, 38.5f), new Vector3(0.5f, WallHeight, 36f), Stone);

            // South side: the Amphitheatre's north wall fills the middle; these close the corners.
            Block(geo, "Wall_S_W", new Vector3(-16.5f, y, 20.25f), new Vector3(8f, WallHeight, 0.5f), Stone);
            Block(geo, "Wall_S_E", new Vector3(16.5f, y, 20.25f), new Vector3(8f, WallHeight, 0.5f), Stone);

            // North wall with a 4 m gate opening to the Library (locked for now).
            Block(geo, "Wall_N_W", new Vector3(-11.25f, y, 56.25f), new Vector3(18.5f, WallHeight, 0.5f), Stone);
            Block(geo, "Wall_N_E", new Vector3(11.25f, y, 56.25f), new Vector3(18.5f, WallHeight, 0.5f), Stone);
            Block(geo, "Wall_N_Lintel", new Vector3(0f, 6f, 56.25f), new Vector3(4f, 4f, 0.5f), Stone);
            Block(geo, "Gate_Library_Locked", new Vector3(0f, 2f, 56.25f), new Vector3(4f, 4f, 0.3f), Concordat);
        }

        // Pillars every 4 m with a roof slab: a darker, covered route along each side wall.
        private static void BuildArcades(Transform geo)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                string suffix = side < 0 ? "W" : "E";
                for (int i = 0; i < 8; i++)
                {
                    float z = 24f + 4f * i;
                    Block(geo, $"Arcade_{suffix}_Pillar{i}", new Vector3(16.5f * side, 2f, z), new Vector3(0.7f, 4f, 0.7f), Stone);
                }
                Block(geo, $"Arcade_{suffix}_Roof", new Vector3(18.15f * side, 4.2f, 38.25f), new Vector3(4.2f, 0.4f, 35.5f), Dark);
            }
        }

        private static void BuildCover(Transform geo)
        {
            Block(geo, "Fountain_Basin", new Vector3(0f, 0.4f, 38f), new Vector3(5f, 0.8f, 5f), Stone);
            Block(geo, "Fountain_Column", new Vector3(0f, 2f, 38f), new Vector3(0.8f, 2.4f, 0.8f), Stone);

            // Hedges, 1.2 m high: a crouching player (1.1 m) is hidden behind them.
            Block(geo, "Hedge_Entry_W", new Vector3(-3.5f, 0.6f, 24f), new Vector3(3f, 1.2f, 1.2f), Hedge);
            Block(geo, "Hedge_Entry_E", new Vector3(3.5f, 0.6f, 24f), new Vector3(3f, 1.2f, 1.2f), Hedge);
            Block(geo, "Hedge_SW", new Vector3(-9f, 0.6f, 30f), new Vector3(5f, 1.2f, 1.2f), Hedge);
            Block(geo, "Hedge_SE", new Vector3(9f, 0.6f, 30f), new Vector3(5f, 1.2f, 1.2f), Hedge);
            Block(geo, "Hedge_NW", new Vector3(-9f, 0.6f, 46f), new Vector3(5f, 1.2f, 1.2f), Hedge);
            Block(geo, "Hedge_NE", new Vector3(9f, 0.6f, 46f), new Vector3(5f, 1.2f, 1.2f), Hedge);

            // Concordat additions: sandbags guarding the gate, a stack of supply crates, searchlight platform.
            Block(geo, "Sandbags_W", new Vector3(-5f, 0.45f, 51.5f), new Vector3(3.5f, 0.9f, 0.8f), Concordat);
            Block(geo, "Sandbags_E", new Vector3(5f, 0.45f, 51.5f), new Vector3(3.5f, 0.9f, 0.8f), Concordat);
            Block(geo, "Crate_0", new Vector3(13f, 0.6f, 50f), new Vector3(1.2f, 1.2f, 1.2f), Wood);
            Block(geo, "Crate_1", new Vector3(13.2f, 0.6f, 51.4f), new Vector3(1.2f, 1.2f, 1.2f), Wood);
            Block(geo, "Crate_2", new Vector3(13.1f, 1.8f, 50.6f), new Vector3(1.2f, 1.2f, 1.2f), Wood);
            Block(geo, "Searchlight_Platform", new Vector3(-12f, 1.5f, 52f), new Vector3(3f, 3f, 3f), Concordat);
            Block(geo, "Searchlight_Housing", new Vector3(-12f, 3.5f, 52f), new Vector3(0.8f, 1f, 0.8f), Concordat);
        }

        private static void PlaceMarkers(Transform markers)
        {
            Marker(markers, "Checkpoint_Courtyard", new Vector3(0f, 0f, 22f), 0f, MarkerColor.Green);
            Marker(markers, "SearchlightMount", new Vector3(-12f, 4.1f, 52f), 135f, MarkerColor.Orange);
            Marker(markers, "PickupSpot_Resonator_0", new Vector3(-18f, 0f, 30f), 0f, MarkerColor.Purple);
            Marker(markers, "PickupSpot_Resonator_1", new Vector3(18f, 0f, 42f), 0f, MarkerColor.Purple);

            Transform routeA = Group(markers, "PatrolRoute_A_West");
            Vector3[] a = { new Vector3(-14f, 0f, 25f), new Vector3(-14f, 0f, 46f), new Vector3(-6f, 0f, 48f), new Vector3(-6f, 0f, 34f) };
            for (int i = 0; i < a.Length; i++) Marker(routeA, $"Waypoint_{i}", a[i], 0f, MarkerColor.Yellow);

            Transform routeB = Group(markers, "PatrolRoute_B_East");
            Vector3[] b = { new Vector3(13f, 0f, 26f), new Vector3(13f, 0f, 44f), new Vector3(6f, 0f, 48f), new Vector3(6f, 0f, 34f) };
            for (int i = 0; i < b.Length; i++) Marker(routeB, $"Waypoint_{i}", b[i], 0f, MarkerColor.Yellow);
        }
    }
}
