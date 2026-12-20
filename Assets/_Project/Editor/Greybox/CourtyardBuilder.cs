// Zone 2 — Courtyard (night). An enclosed 40 x 36 m cobbled cloister north of the Amphitheatre door:
//   two-storey gothic walls (lit lancet windows above), covered arcades of columns on the west and east sides
//   (shadow routes), a central fountain, waist-high hedges (1.2 m: hide while crouching), Concordat sandbags
//   and crates before the locked arched gate to the Library, and a searchlight platform. Two patrol loops and
//   two resonator pickups are marked for the AI and gadget steps.
// Interior: x -20..20, z 20.5..56, walls 8 m high. All positions are local to the zone root.
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class CourtyardBuilder
    {
        public const string RootName = "Zone2_Courtyard";

        public static void Build(Transform level)
        {
            Transform zone = Group(level, RootName);
            BuildGeometry(zone);
            PlaceMarkers(Group(zone, "Markers"));
        }

        public static void BuildGeometry(Transform zone)
        {
            Transform geo = Group(zone, "Geometry");
            BuildWalls(geo);
            BuildArcades(geo);
            BuildCover(geo);
            BuildPosters(Group(geo, "Posters"));
        }

        // GDD: Concordat propaganda on the occupied courtyard. Posters on the north wall either side of the gate and on
        // the south corners, facing into the courtyard. Decoration only: no collider.
        private static void BuildPosters(Transform group)
        {
            foreach (float x in new[] { -12f, -7.5f, 7.5f, 12f })
                PropKit.OnWall(group, "PROP_Poster", new Vector3(x, 1.3f, 50f), Vector3.forward, x * 0.4f);
            foreach (float x in new[] { -16f, 16f })
                PropKit.OnWall(group, "PROP_Poster", new Vector3(x, 1.3f, 26f), Vector3.back, -x * 0.3f);
        }

        // Every side is two 4 m courses: plain below (plaster where the arcade roof covers it), windows above.
        private static void BuildWalls(Transform geo)
        {
            foreach (float x in new[] { -20.25f, 20.25f })
            {
                string side = x < 0 ? "W" : "E";
                WallRun(geo, $"Wall_{side}_Lower", new Vector3(x, 0f, 20.5f), new Vector3(x, 0f, 56f), All("Wall_4m_Plaster"));
                WallRun(geo, $"Wall_{side}_Upper", new Vector3(x, 4f, 20.5f), new Vector3(x, 4f, 56f), All("Wall_Window_4m"));
            }

            // South side: the Amphitheatre's 8 m north facade fills the middle; these close the corners.
            foreach (float sign in new[] { -1f, 1f })
            {
                string side = sign < 0 ? "W" : "E";
                Vector3 a = new Vector3(20f * sign, 0f, 20.25f), b = new Vector3(12.5f * sign, 0f, 20.25f);
                WallRun(geo, $"Wall_S_{side}_Lower", a, b, All("Wall_4m"));
                WallRun(geo, $"Wall_S_{side}_Upper", a + Vector3.up * 4f, b + Vector3.up * 4f, All("Wall_Window_4m"));
            }

            // North side: the 8 m arched gate to the Library in the middle.
            Module(geo, "Wall_Gate_4m", new Vector3(0f, 0f, 56.25f), 0f, null, "Wall_N_Gate");
            foreach (float sign in new[] { -1f, 1f })
            {
                string side = sign < 0 ? "W" : "E";
                Vector3 a = new Vector3(20f * sign, 0f, 56.25f), b = new Vector3(2f * sign, 0f, 56.25f);
                WallRun(geo, $"Wall_N_{side}_Lower", a, b, All("Wall_4m"));
                WallRun(geo, $"Wall_N_{side}_Upper", a + Vector3.up * 4f, b + Vector3.up * 4f, All("Wall_Window_4m"));
            }
            // The gate's barrier is a gameplay object (ZoneGate), built by setup step 14, not part of the geometry.

            // Corner piers, both courses.
            foreach (float x in new[] { -20.25f, 20.25f })
            foreach (float z in new[] { 20.25f, 56.25f })
            {
                Module(geo, "Pillar_4m", new Vector3(x, 0f, z), 0f);
                Module(geo, "Pillar_4m", new Vector3(x, 4f, z), 0f);
            }
        }

        // Columns every 4 m carrying a slate roof: a darker, covered route along each side wall.
        private static void BuildArcades(Transform geo)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                string suffix = side < 0 ? "W" : "E";
                for (int i = 0; i < 8; i++)
                    Module(geo, "Column_4m", new Vector3(16.5f * side, 0f, 24f + 4f * i), 0f, null, $"Arcade_{suffix}_Column{i}");
                Box(geo, $"Arcade_{suffix}_Beam", new Vector3(16.5f * side, 3.9f, 38.25f), new Vector3(0.5f, 0.3f, 35.5f), "Wood");
                Box(geo, $"Arcade_{suffix}_Roof", new Vector3(18.15f * side, 4.2f, 38.25f), new Vector3(4.2f, 0.4f, 35.5f), "Roof");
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
            Box(geo, "Hedge_Entry_W", new Vector3(-3.5f, 0.6f, 24f), new Vector3(3f, 1.2f, 1.2f), "Hedge");
            Box(geo, "Hedge_Entry_E", new Vector3(3.5f, 0.6f, 24f), new Vector3(3f, 1.2f, 1.2f), "Hedge");
            Box(geo, "Hedge_SW", new Vector3(-9f, 0.6f, 30f), new Vector3(5f, 1.2f, 1.2f), "Hedge");
            Box(geo, "Hedge_SE", new Vector3(9f, 0.6f, 30f), new Vector3(5f, 1.2f, 1.2f), "Hedge");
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
