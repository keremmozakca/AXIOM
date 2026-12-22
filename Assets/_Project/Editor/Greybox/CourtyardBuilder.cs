// Zone 2 — Courtyard (night), REDESIGN_PLAN §5.2. The old cloister (x -20..20) between the main block's facade
// (south) and the Library (north), extended east to x 44 round the free-standing Clock Tower. Entered from the west
// gate in the balustrade (coming from the open-air theatre). Inside the cloister:
//   two-storey gothic walls (lit lancet windows above), covered arcades of columns on the west and east sides
//   (shadow routes), a central fountain, waist-high hedges (1.2 m: hide while crouching), Concordat sandbags
//   and crates before the locked arched gate to the Library, and a searchlight platform. Two patrol loops and
//   two resonator pickups are marked for the AI and gadget steps.
// Interior: x -20..44, z 26.5..56. All positions are local to the zone root (= world).
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class CourtyardBuilder
    {
        public const string RootName = "Zone2_Courtyard";

        public static void Build(Transform level) => BuildGeometry(Group(level, RootName));

        public static void BuildGeometry(Transform zone)
        {
            Transform geo = Group(zone, "Geometry");
            PlaceMarkers(Group(zone, "Markers")); // moved in place on every run, so references survive
            BuildWalls(geo);
            BuildArcades(geo);
            BuildCover(geo);
            BuildPosters(Group(geo, "Posters"));
        }

        // GDD: Concordat propaganda on the occupied courtyard. Posters on the north wall either side of the gate and on
        // the facade's buttresses, facing into the courtyard. Decoration only: no collider.
        private static void BuildPosters(Transform group)
        {
            foreach (float x in new[] { -12f, -7.5f, 7.5f, 12f })
                PropKit.OnWall(group, "PROP_Poster", new Vector3(x, 1.3f, 50f), Vector3.forward, x * 0.4f);
            // South side: pasted on the front of the facade's buttresses (x +-17.1, MainBlockOrnaments).
            foreach (float x in new[] { -17.1f, 17.1f })
                PropKit.OnWall(group, "PROP_Poster", new Vector3(x, 1.3f, 32f), Vector3.back, -x * 0.3f);
        }

        public const float South = MainBlockBuilder.Facade, North = 56.25f, WestEdge = -20.25f, EastEdge = 44.25f;
        public static readonly Vector3 WestGate = new Vector3(WestEdge, 0f, 40f);

        // REDESIGN_PLAN §5.2. South: the main block's facade (built by MainBlockBuilder). West: a low balustrade with
        // the west gate, the forest beyond. North: the Library's gate wall, then open to the Service Walk (x 16..28),
        // then a low wall. East: the extension round the Clock Tower, closed by a low wall with railings over the city.
        private static void BuildWalls(Transform geo)
        {
            ServiceWalkBuilder.LowWall(geo, "Balustrade_W_S", new Vector3(WestEdge, 0f, South), new Vector3(WestEdge, 0f, WestGate.z - 2f), "Balustrade_4m", 0.4f);
            ServiceWalkBuilder.LowWall(geo, "Balustrade_W_N", new Vector3(WestEdge, 0f, WestGate.z + 2f), new Vector3(WestEdge, 0f, North), "Balustrade_4m", 0.4f);
            foreach (float z in new[] { WestGate.z - 2f, WestGate.z + 2f })
                Module(geo, "Pillar_4m", new Vector3(WestEdge, 0f, z), 0f, null, $"WestGate_Pier_{z:0}");

            // North side: the arched gate to the Library in the middle, two storeys up to x +-16 (the Library front).
            Module(geo, "Wall_Gate_4m", new Vector3(0f, 0f, North), 0f, null, "Wall_N_Gate");
            foreach (float sign in new[] { -1f, 1f })
            {
                string side = sign < 0 ? "W" : "E";
                Vector3 a = new Vector3(16.25f * sign, 0f, North), b = new Vector3(2f * sign, 0f, North);
                WallRun(geo, $"Wall_N_{side}_Lower", a, b, All("Wall_4m"));
                WallRun(geo, $"Wall_N_{side}_Upper", a + Vector3.up * 4f, b + Vector3.up * 4f, All("Wall_Window_4m"));
            }
            ServiceWalkBuilder.LowWall(geo, "LowWall_N_W", new Vector3(WestEdge, 0f, North), new Vector3(-16.5f, 0f, North));
            ServiceWalkBuilder.LowWall(geo, "LowWall_N_E", new Vector3(ServiceWalkBuilder.EastEdge, 0f, North), new Vector3(EastEdge, 0f, North));
            // The gate's barrier is a gameplay object (ZoneGate), built by setup step 14, not part of the geometry.

            // East extension: low wall with railings over the city; south of it, the main block ends at x 32.
            ServiceWalkBuilder.LowWall(geo, "LowWall_E", new Vector3(EastEdge, 0f, South), new Vector3(EastEdge, 0f, North));
            ServiceWalkBuilder.LowWall(geo, "LowWall_S_E", new Vector3(32.5f, 0f, South), new Vector3(EastEdge, 0f, South));
        }

        // Columns every 4 m carrying a slate roof: a darker, covered route along each side of the old cloister.
        private static void BuildArcades(Transform geo)
        {
            const int columns = 7;
            float length = (columns - 1) * 4f + 4f, centre = South + 2f + (columns - 1) * 2f;
            foreach (float side in new[] { -1f, 1f })
            {
                string suffix = side < 0 ? "W" : "E";
                for (int i = 0; i < columns; i++)
                    Module(geo, "Column_4m", new Vector3(16.5f * side, 0f, South + 2f + 4f * i), 0f, null, $"Arcade_{suffix}_Column{i}");
                Box(geo, $"Arcade_{suffix}_Beam", new Vector3(16.5f * side, 3.9f, centre), new Vector3(0.5f, 0.3f, length), "Wood");
                Box(geo, $"Arcade_{suffix}_Roof", new Vector3(18.15f * side, 4.2f, centre), new Vector3(4.2f, 0.4f, length), "Roof");
            }
        }

        private static void BuildCover(Transform geo)
        {
            // The fountain model (PROP_Fountain) stands on the basin box; the other boxes keep only their colliders.
            bool fountain = PropKit.Dress(Box(geo, "Fountain_Basin", new Vector3(0f, 0.4f, 38f), new Vector3(5f, 0.8f, 5f), "Stone"), "PROP_Fountain") != null;
            GameObject[] fountainParts =
            {
                Box(geo, "Fountain_Rim", new Vector3(0f, 0.85f, 38f), new Vector3(5.3f, 0.1f, 5.3f), "Marble"),
                Box(geo, "Fountain_Column", new Vector3(0f, 2f, 38f), new Vector3(0.8f, 2.4f, 0.8f), "Stone"),
                Box(geo, "Fountain_Bowl", new Vector3(0f, 3.25f, 38f), new Vector3(1.6f, 0.2f, 1.6f), "Marble"),
            };
            if (fountain) foreach (GameObject part in fountainParts) PropKit.Hide(part);

            // Hedges, 1.2 m high: a crouching player (1.1 m) is hidden behind them.
            Box(geo, "Hedge_Gate_W", new Vector3(-3.5f, 0.6f, 30.5f), new Vector3(3f, 1.2f, 1.2f), "Hedge");
            Box(geo, "Hedge_Gate_E", new Vector3(3.5f, 0.6f, 30.5f), new Vector3(3f, 1.2f, 1.2f), "Hedge");
            Box(geo, "Hedge_SW", new Vector3(-9f, 0.6f, 33f), new Vector3(5f, 1.2f, 1.2f), "Hedge");
            Box(geo, "Hedge_SE", new Vector3(9f, 0.6f, 33f), new Vector3(5f, 1.2f, 1.2f), "Hedge");
            Box(geo, "Hedge_WestGate", new Vector3(-12f, 0.6f, 38f), new Vector3(1.2f, 1.2f, 4f), "Hedge");
            Box(geo, "Hedge_NW", new Vector3(-9f, 0.6f, 46f), new Vector3(5f, 1.2f, 1.2f), "Hedge");
            Box(geo, "Hedge_NE", new Vector3(9f, 0.6f, 46f), new Vector3(5f, 1.2f, 1.2f), "Hedge");

            // Concordat additions: sandbags guarding the gate, a stack of supply crates, searchlight platform.
            PropKit.Dress(Box(geo, "Sandbags_W", new Vector3(-5f, 0.45f, 51.5f), new Vector3(3.5f, 0.9f, 0.8f), "Sandbag"), "PROP_SandbagWall", 180f);
            PropKit.Dress(Box(geo, "Sandbags_E", new Vector3(5f, 0.45f, 51.5f), new Vector3(3.5f, 0.9f, 0.8f), "Sandbag"), "PROP_SandbagWall", 180f);
            PropKit.Dress(Box(geo, "Crate_0", new Vector3(13f, 0.6f, 50f), new Vector3(1.2f, 1.2f, 1.2f), "Planks"), "PROP_Crate", 8f);
            PropKit.Dress(Box(geo, "Crate_1", new Vector3(13.2f, 0.6f, 51.4f), new Vector3(1.2f, 1.2f, 1.2f), "Planks"), "PROP_Crate", -5f);
            PropKit.Dress(Box(geo, "Crate_2", new Vector3(13.1f, 1.8f, 50.6f), new Vector3(1.2f, 1.2f, 1.2f), "Planks"), "PROP_Crate", 20f);
            Box(geo, "Searchlight_Platform", new Vector3(-12f, 1.5f, 52f), new Vector3(3f, 3f, 3f), "Concordat");
            PropKit.Dress(Box(geo, "Searchlight_Housing", new Vector3(-12f, 3.5f, 52f), new Vector3(0.8f, 1f, 0.8f), "Concordat"), "PROP_SearchlightBase", 135f);
        }

        private static void PlaceMarkers(Transform markers)
        {
            Marker(markers, "Checkpoint_Courtyard", WestGate + new Vector3(3f, 0f, 0f), 90f, MarkerColor.Green);
            Marker(markers, "SearchlightMount", new Vector3(-12f, 4.1f, 52f), 135f, MarkerColor.Orange);
            Marker(markers, "PickupSpot_Resonator_0", new Vector3(-18f, 0f, 30f), 0f, MarkerColor.Purple);
            Marker(markers, "PickupSpot_Resonator_1", new Vector3(18f, 0f, 42f), 0f, MarkerColor.Purple);

            Transform routeA = Group(markers, "PatrolRoute_A_West");
            Vector3[] a = { new Vector3(-14f, 0f, 30f), new Vector3(-14f, 0f, 46f), new Vector3(-6f, 0f, 48f), new Vector3(-6f, 0f, 36f) };
            for (int i = 0; i < a.Length; i++) Marker(routeA, $"Waypoint_{i}", a[i], 0f, MarkerColor.Yellow);

            Transform routeC = Group(markers, "PatrolRoute_C_Tower"); // round the Clock Tower in the east extension
            Vector3[] c = { new Vector3(22f, 0f, 30f), new Vector3(42f, 0f, 30f), new Vector3(42f, 0f, 54f), new Vector3(22f, 0f, 54f) };
            for (int i = 0; i < c.Length; i++) Marker(routeC, $"Waypoint_{i}", c[i], 0f, MarkerColor.Yellow);

            Transform routeB = Group(markers, "PatrolRoute_B_East");
            Vector3[] b = { new Vector3(13f, 0f, 30f), new Vector3(13f, 0f, 44f), new Vector3(6f, 0f, 48f), new Vector3(6f, 0f, 36f) };
            for (int i = 0; i < b.Length; i++) Marker(routeB, $"Waypoint_{i}", b[i], 0f, MarkerColor.Yellow);
        }
    }
}
