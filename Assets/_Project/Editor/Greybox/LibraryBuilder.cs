// Zone 3 — the Great Library, entered through the Courtyard's arched north gate.
//   Reading hall (z 56.5..84.5): 12 m tall, three courses of wall with moonlit lancet windows on top, a wooden
//   ceiling on beams. A U-shaped upper gallery at 4 m runs along the west, north and east walls, reached by two
//   stairs beside the entrance and carried by columns. Below: reading desks (lamp-lit islands) between rows of
//   tall shelves (dark lanes), alcoves of shelves under the galleries.
//   Archive (z 85..96.5): a low (5 m) dark room behind a locked door under the north gallery, filled with
//   stacks; the Laboratory wing door is in its north wall.
// Interior x -16..16. All positions are local to the zone root (= world). Furniture: LibraryFurnitureBuilder.
using Unity.AI.Navigation;
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class LibraryBuilder
    {
        public const string RootName = "Zone3_Library";
        public const float GalleryHeight = 4f;

        public static void Build(Transform level) => BuildGeometry(Group(level, RootName));

        public static void BuildGeometry(Transform zone)
        {
            Transform geo = Group(zone, "Geometry");
            BuildShell(geo);
            BuildGallery(geo);
            BuildStairs(geo, -14f);
            BuildStairs(geo, 14f);
            LibraryFurnitureBuilder.Build(geo);
            PlaceMarkers(Group(zone, "Markers")); // markers are moved in place, so routes keep their references
        }

        private static void BuildShell(Transform geo)
        {
            // The floor starts under the Courtyard gate's arch, so the threshold is continuous.
            Floor(geo, "Floor_Library", new Vector3(0f, -0.5f, 76.375f), new Vector3(32.5f, 1f, 40.75f), "Parquet");
            Floor(geo, "Floor_LabThreshold", new Vector3(10f, -0.5f, 98.4f), new Vector3(4f, 1f, 3.3f), "Stone");

            foreach (float x in new[] { -16.25f, 16.25f })
            {
                string side = x < 0 ? "W" : "E";
                Vector3 a = new Vector3(x, 0f, 56.5f), b = new Vector3(x, 0f, 96.5f);
                WallRun(geo, $"Wall_{side}_Lower", a, b, All("Wall_4m"));
                WallRun(geo, $"Wall_{side}_Middle", a + Vector3.up * 4f, b + Vector3.up * 4f, All("Wall_4m_Plaster"));
                WallRun(geo, $"Wall_{side}_Upper", a + Vector3.up * 8f, b + Vector3.up * 8f, All("Wall_Window_4m"));
            }

            // South: the Courtyard's 8 m north wall is the lower part; one more course of windows on top.
            WallRun(geo, "Wall_S_Top", new Vector3(-16f, 8f, 56.25f), new Vector3(16f, 8f, 56.25f), All("Wall_Window_4m"));

            // North: the Laboratory wing door at x = 10.
            WallRun(geo, "Wall_N_Lower_W", new Vector3(-16f, 0f, 96.75f), new Vector3(8f, 0f, 96.75f), All("Wall_4m"));
            Module(geo, "Wall_Door_4m", new Vector3(10f, 0f, 96.75f), 0f, null, "Wall_N_LabDoor");
            Threshold(geo, "LabDoor_Threshold", new Vector3(10f, 0f, 96.75f));
            WallRun(geo, "Wall_N_Lower_E", new Vector3(12f, 0f, 96.75f), new Vector3(16f, 0f, 96.75f), All("Wall_4m"));
            WallRun(geo, "Wall_N_Middle", new Vector3(-16f, 4f, 96.75f), new Vector3(16f, 4f, 96.75f), All("Wall_4m"));
            WallRun(geo, "Wall_N_Upper", new Vector3(-16f, 8f, 96.75f), new Vector3(16f, 8f, 96.75f), All("Wall_Window_4m"));

            // Between the hall and the archive: the archive door at x = -10, under the north gallery.
            WallRun(geo, "Wall_Archive_Lower_W", new Vector3(-16f, 0f, 84.75f), new Vector3(-12f, 0f, 84.75f), All("Wall_4m"));
            Module(geo, "Wall_Door_4m", new Vector3(-10f, 0f, 84.75f), 0f, null, "Wall_Archive_Door");
            Threshold(geo, "ArchiveDoor_Threshold", new Vector3(-10f, 0f, 84.75f));
            WallRun(geo, "Wall_Archive_Lower_E", new Vector3(-8f, 0f, 84.75f), new Vector3(16f, 0f, 84.75f), All("Wall_4m"));
            WallRun(geo, "Wall_Archive_Middle", new Vector3(-16f, 4f, 84.75f), new Vector3(16f, 4f, 84.75f), All("Wall_4m_Plaster"));
            WallRun(geo, "Wall_Archive_Upper", new Vector3(-16f, 8f, 84.75f), new Vector3(16f, 8f, 84.75f), All("Wall_4m"));

            foreach (float x in new[] { -16.25f, 16.25f })
            foreach (float z in new[] { 56.25f, 96.75f })
            for (int course = 0; course < 3; course++)
                Module(geo, "Pillar_4m", new Vector3(x, 4f * course, z), 0f);

            // Hall ceiling on beams, the archive's low ceiling, one slate roof over everything.
            Box(geo, "Ceiling_Hall", new Vector3(0f, 12.15f, 70.5f), new Vector3(32.5f, 0.3f, 28.5f), "Wood");
            for (int i = 0; i < 6; i++)
                Box(geo, $"Ceiling_Beam_{i}", new Vector3(0f, 11.8f, 60.5f + 4f * i), new Vector3(32f, 0.4f, 0.3f), "Wood");
            Box(geo, "Ceiling_Archive", new Vector3(0f, 5.15f, 90.75f), new Vector3(32f, 0.3f, 11.5f), "Wood");
            Box(geo, "Roof_Library", new Vector3(0f, 12.5f, 76.5f), new Vector3(33.5f, 0.4f, 41f), "Roof");
        }

        // West and east wings (x 12..16) from the stair tops (z 66.75) to the archive wall, and the north wing
        // (z 80.5..84.5) joining them. Railings on the inner edges, columns underneath.
        private static void BuildGallery(Transform geo)
        {
            float top = GalleryHeight;
            foreach (float side in new[] { -1f, 1f })
            {
                string s = side < 0 ? "W" : "E";
                Floor(geo, $"Gallery_{s}", new Vector3(14f * side, top - 0.25f, 75.625f), new Vector3(4f, 0.5f, 17.75f), "Planks");
                WallRun(geo, $"Railing_{s}", new Vector3(12f * side, top, 66.75f), new Vector3(12f * side, top, 80.5f), All("Railing_4m"));
                foreach (float z in new[] { 68.75f, 72.75f, 76.75f })
                    Module(geo, "Column_4m", new Vector3(12f * side, 0f, z), 0f, null, $"Gallery_{s}_Column_{z:0}");
            }
            Floor(geo, "Gallery_N", new Vector3(0f, top - 0.25f, 82.5f), new Vector3(24f, 0.5f, 4f), "Planks");
            WallRun(geo, "Railing_N", new Vector3(-12f, top, 80.5f), new Vector3(12f, top, 80.5f), All("Railing_4m"));
            foreach (float x in new[] { -12f, -8f, -4f, 4f, 8f, 12f })
                Module(geo, "Column_4m", new Vector3(x, 0f, 80.5f), 0f, null, $"Gallery_N_Column_{x:0}");
        }

        // Two kit flights of 2 m with a landing, rising north from the entrance to the gallery (z 56.75 -> 66.75).
        private static void BuildStairs(Transform geo, float x)
        {
            string s = x < 0 ? "W" : "E";
            var wide = new Vector3(1.75f, 1f, 1f); // 3.5 m wide
            Walkable(Module(geo, "Stairs_2m_Stone", new Vector3(x, 0f, 56.75f), 0f, wide, $"Stairs_{s}_Lower"));
            Floor(geo, $"Stairs_{s}_Landing", new Vector3(x, 1f, 61.75f), new Vector3(3.5f, 2f, 2f), "Stone");
            // Walkable like the flight on top of it: a "not walkable" block whose top meets the first step would
            // cut the NavMesh at the foot of the upper flight.
            Floor(geo, $"Stairs_{s}_Base", new Vector3(x, 1f, 64.75f), new Vector3(3.5f, 2f, 4f), "Stone");
            Walkable(Module(geo, "Stairs_2m_Stone", new Vector3(x, 2f, 62.75f), 0f, wide, $"Stairs_{s}_Upper"));
        }

        // A walkable stone step through a door module (the module itself is not walkable, like the
        // Amphitheatre's north door).
        private static void Threshold(Transform geo, string name, Vector3 doorBottom) =>
            Floor(geo, name, doorBottom + new Vector3(0f, -0.5f, 0f), new Vector3(2.5f, 1f, 0.5f), "Stone");

        // Kit modules are placed as not walkable; stairs are the exception.
        private static void Walkable(GameObject module) => Object.DestroyImmediate(module.GetComponent<NavMeshModifier>());

        private static void PlaceMarkers(Transform markers)
        {
            Marker(markers, "Checkpoint_Library", new Vector3(0f, 0f, 61f), 0f, MarkerColor.Green);

            // Hall guard: a loop through the desk islands and along the shelf lanes on the ground floor. It starts at
            // the far end, so a player respawning at the checkpoint is not standing next to him.
            Route(markers, "PatrolRoute_Hall", new Vector3(0f, 0f, 79.5f), new Vector3(10.5f, 0f, 69.5f),
                new Vector3(2.5f, 0f, 64f), new Vector3(-10.5f, 0f, 74.5f));
            // Archivist (carries the archive key): up and down the west and north galleries.
            float y = GalleryHeight;
            Route(markers, "PatrolRoute_Gallery", new Vector3(-14f, y, 69f), new Vector3(-14f, y, 82.5f),
                new Vector3(10f, y, 82.5f), new Vector3(-14f, y, 82.5f));
        }

        private static void Route(Transform markers, string name, params Vector3[] points)
        {
            Transform route = Group(markers, name);
            for (int i = 0; i < points.Length; i++) Marker(route, $"Waypoint_{i}", points[i], 0f, MarkerColor.Yellow);
        }
    }
}
