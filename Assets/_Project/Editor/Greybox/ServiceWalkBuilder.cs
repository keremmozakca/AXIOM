// Zone 4b — the Service Walk (REDESIGN_PLAN §5.3): an outdoor cobbled lane from the Laboratory's service door
// (capacitor hall, east wall) south along the Library and Laboratory's east walls back to the Courtyard's east part,
// where the Clock Tower stands. Its east side is a low wall with iron railings over the city in the valley.
// Floor, low walls with an iron fence, the Concordat's checkpoint; the street lamps are in MainBlockLightsBuilder. Positions are local to the zone root (= world).
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class ServiceWalkBuilder
    {
        public const string RootName = "Zone4b_ServiceWalk";
        public const float EastEdge = 28.25f, SouthEnd = 56.25f, NorthEnd = 133.25f;

        public static void Build(Transform level) => BuildGeometry(Group(level, RootName));

        public static void BuildGeometry(Transform zone)
        {
            Transform geo = Group(zone, "Geometry");
            PlaceMarkers(Group(zone, "Markers")); // moved in place on every run, so references survive
            // Along the Library and the main lab (east walls at x 16.25), then wider along the capacitor hall (x 12.25).
            Floor(geo, "Floor_Walk_S", new Vector3(22.375f, -0.5f, 87.75f), new Vector3(11.75f, 1f, 63f), "Cobble");
            Floor(geo, "Floor_Walk_N", new Vector3(20.375f, -0.5f, 126.25f), new Vector3(15.75f, 1f, 14f), "Cobble");
            LowWall(geo, "EastWall", new Vector3(EastEdge, 0f, SouthEnd), new Vector3(EastEdge, 0f, NorthEnd));
            LowWall(geo, "NorthWall", new Vector3(12.5f, 0f, NorthEnd), new Vector3(EastEdge, 0f, NorthEnd));
            // The Laboratory's own walls close the west side (x 16.25, and x 12.25 along the capacitor hall).
            BuildCheckpointPost(Furnish.Group(geo, "ConcordatPost"));
        }

        // The Concordat's checkpoint half-way (R4): two sandbag walls with a gap in the middle (cover on both sides of
        // the patrol line at x 22), crates and fuel barrels, a searchlight turned to the city, banners and posters.
        private static void BuildCheckpointPost(Transform post)
        {
            var sandbags = new Vector3(3.5f, 0.9f, 0.8f);
            var crate = Vector3.one * 1.2f;
            var barrel = new Vector3(0.6f, 0.9f, 0.6f);
            Furnish.Stand(post, "PROP_SandbagWall", sandbags, new Vector3(18.6f, 0f, 90f), 0f);
            Furnish.Stand(post, "PROP_SandbagWall", sandbags, new Vector3(25.7f, 0f, 90f), 0f);
            foreach (Vector3 p in new[] { new Vector3(17.2f, 0f, 92.4f), new Vector3(17.3f, 0f, 93.8f), new Vector3(17.2f, 1.2f, 93f), new Vector3(27f, 0f, 77f) })
                Furnish.Stand(post, "PROP_Crate", crate, p, p.z * 37f % 24f - 12f);
            foreach (Vector3 p in new[] { new Vector3(27.3f, 0f, 92.2f), new Vector3(26.6f, 0f, 92.5f), new Vector3(27.2f, 0f, 92.95f),
                         new Vector3(17f, 0f, 104.4f), new Vector3(17.1f, 0f, 105.1f), new Vector3(27.3f, 0f, 78.4f) })
                Furnish.Stand(post, "PROP_Barrel", barrel, p, 0f);
            Furnish.Stand(post, "PROP_SearchlightBase", new Vector3(0.8f, 1f, 0.8f), new Vector3(27.1f, 0f, 87.6f), 90f);
            PropKit.Place(post, "PROP_SearchlightDrum", new Vector3(27.1f, 1.6f, 87.6f), 90f);
            foreach (float z in new[] { 87f, 93.2f }) PropKit.OnWall(post, "PROP_Banner", new Vector3(20f, 1.6f, z), Vector3.left);
            foreach (float z in new[] { 66f, 78f, 90f, 101f, 113f }) PropKit.OnWall(post, "PROP_Poster", new Vector3(20f, 1.3f, z), Vector3.left, z % 7f - 3f);
        }

        // 1.2 m stone wall with a cast-iron spear fence on top (F6), plus an invisible 3 m collider so nobody climbs over it.
        // topModule / height: the courtyard's west edge uses a 0.4 m plinth with the stone balustrade (R2) instead.
        public static void LowWall(Transform geo, string name, Vector3 from, Vector3 to, string topModule = "Fence_Iron_4m",
            float height = 1.2f)
        {
            Vector3 centre = (from + to) * 0.5f;
            Vector3 span = to - from;
            bool alongX = Mathf.Abs(span.x) > Mathf.Abs(span.z);
            Vector3 size = alongX ? new Vector3(span.magnitude, height, 0.6f) : new Vector3(0.6f, height, span.magnitude);
            Box(geo, name, centre + new Vector3(0f, height * 0.5f, 0f), size, "Stone");
            WallRun(geo, name + "_Railing", from + Vector3.up * height, to + Vector3.up * height, All(topModule));
            GameObject blocker = Box(geo, name + "_Blocker", centre + new Vector3(0f, 2.7f, 0f),
                new Vector3(size.x, 3f, size.z), "Stone");
            Object.DestroyImmediate(blocker.GetComponent<MeshRenderer>());
            Object.DestroyImmediate(blocker.GetComponent<MeshFilter>());
        }

        private static void PlaceMarkers(Transform markers)
        {
            Marker(markers, "Checkpoint_ServiceWalk", LabBuilder.ServiceDoor + new Vector3(2.5f, 0f, 0f), 180f, MarkerColor.Green);
            Transform route = Group(markers, "PatrolRoute_ServiceWalk");
            Vector3[] points = { new Vector3(22f, 0f, 112f), new Vector3(22f, 0f, 70f) };
            for (int i = 0; i < points.Length; i++) Marker(route, $"Waypoint_{i}", points[i], 0f, MarkerColor.Yellow);
        }
    }
}
