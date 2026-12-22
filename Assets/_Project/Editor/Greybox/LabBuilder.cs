// Zone 4 — the Laboratory wing, entered from the back of the Library archive (door at x = 10, z = 96.75).
//   Main lab (x -8..16, z 97..119, 8 m): workbenches, tall machine cabinets along the walls, two Tesla coils;
//   the fuse box on the west wall, the panel door to the capacitor hall in the north wall (x = 4).
//   Capacitor hall (x -4..12, z 119..133, 12 m): the HELIOS capacitor on its platform in the middle, its control
//   console in front; the service door in the east wall (z = 126) leads out to the Service Walk and back to the
//   Courtyard, where the free-standing Clock Tower stands (REDESIGN_PLAN §5.3).
// The Library's north wall is the lab's south wall. Positions are local to the zone root (= world).
// Furniture and machines: LabFurnitureBuilder. Lamps: LabLightsBuilder. Gameplay: LabGameplayBuilder.
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class LabBuilder
    {
        public const string RootName = "Zone4_Lab";
        public static readonly Vector3 PanelDoor = new Vector3(4f, 0f, 119.25f);
        public static readonly Vector3 ServiceDoor = new Vector3(12.25f, 0f, 126f); // east wall of the capacitor hall

        public static void Build(Transform level) => BuildGeometry(Group(level, RootName));

        public static void BuildGeometry(Transform zone)
        {
            Transform geo = Group(zone, "Geometry");
            BuildMainLab(geo);
            BuildCapacitorHall(geo);
            LabFurnitureBuilder.Build(geo);
            PlaceMarkers(Group(zone, "Markers")); // markers are moved in place, so routes keep their references
        }

        private static void BuildMainLab(Transform geo)
        {
            Floor(geo, "Floor_Lab", new Vector3(4f, -0.5f, 108.05f), new Vector3(24.5f, 1f, 22.6f), "Stone");
            foreach (float x in new[] { -8.25f, 16.25f })
            {
                string side = x < 0 ? "W" : "E";
                Vector3 a = new Vector3(x, 0f, 97f), b = new Vector3(x, 0f, 119f);
                WallRun(geo, $"Wall_{side}_Lower", a, b, All("Wall_4m"));
                WallRun(geo, $"Wall_{side}_Upper", a + Vector3.up * 4f, b + Vector3.up * 4f, All("Wall_Window_4m"));
            }

            // North: the panel door to the capacitor hall.
            WallRun(geo, "Wall_N_Lower_W", new Vector3(-8f, 0f, PanelDoor.z), new Vector3(2f, 0f, PanelDoor.z), All("Wall_4m"));
            Module(geo, "Wall_Door_4m", PanelDoor, 0f, null, "Wall_N_PanelDoor");
            Threshold(geo, "PanelDoor_Threshold", PanelDoor);
            WallRun(geo, "Wall_N_Lower_E", new Vector3(6f, 0f, PanelDoor.z), new Vector3(16f, 0f, PanelDoor.z), All("Wall_4m"));
            WallRun(geo, "Wall_N_Upper", new Vector3(-8f, 4f, PanelDoor.z), new Vector3(16f, 4f, PanelDoor.z), All("Wall_4m_Plaster"));

            foreach (float x in new[] { -8.25f, 16.25f })
            foreach (float z in new[] { 96.75f, 119.25f })
            for (int course = 0; course < 2; course++)
                Module(geo, "Pillar_4m", new Vector3(x, 4f * course, z), 0f);

            Box(geo, "Ceiling_Lab", new Vector3(4f, 8.15f, 108f), new Vector3(24.5f, 0.3f, 22.5f), "Wood");
            for (int i = 0; i < 5; i++)
                Box(geo, $"Ceiling_Beam_{i}", new Vector3(4f, 7.8f, 100f + 4.5f * i), new Vector3(24f, 0.4f, 0.3f), "Wood");
            Box(geo, "Roof_Lab", new Vector3(4f, 8.5f, 108f), new Vector3(25.5f, 0.4f, 23.5f), "Roof");
        }

        private static void BuildCapacitorHall(Transform geo)
        {
            Floor(geo, "Floor_Capacitor", new Vector3(4f, -0.5f, 126.3f), new Vector3(16.5f, 1f, 14.2f), "Stone");
            foreach (float x in new[] { -4.25f, 12.25f })
            {
                string side = x < 0 ? "W" : "E";
                Vector3 a = new Vector3(x, 0f, 119.5f), b = new Vector3(x, 0f, 133f);
                if (x < 0) WallRun(geo, $"Cap_Wall_{side}_Lower", a, b, All("Wall_4m"));
                else
                {
                    // East: the service door out to the Service Walk.
                    WallRun(geo, "Cap_Wall_E_Lower_S", a, new Vector3(x, 0f, ServiceDoor.z - 2f), All("Wall_4m"));
                    Module(geo, "Wall_Door_4m", ServiceDoor, 90f, null, "Cap_Wall_E_ServiceDoor");
                    Floor(geo, "ServiceDoor_Threshold", ServiceDoor + new Vector3(0f, -0.5f, 0f), new Vector3(0.5f, 1f, 2.5f), "Stone");
                    WallRun(geo, "Cap_Wall_E_Lower_N", new Vector3(x, 0f, ServiceDoor.z + 2f), b, All("Wall_4m"));
                }
                WallRun(geo, $"Cap_Wall_{side}_Middle", a + Vector3.up * 4f, b + Vector3.up * 4f, All("Wall_4m_Plaster"));
                WallRun(geo, $"Cap_Wall_{side}_Upper", a + Vector3.up * 8f, b + Vector3.up * 8f, All("Wall_Window_4m"));
            }
            // The main lab's north wall is 8 m tall; the hall above it gets one more course.
            WallRun(geo, "Cap_Wall_S_Top", new Vector3(-4f, 8f, PanelDoor.z), new Vector3(12f, 8f, PanelDoor.z), All("Wall_4m"));

            // North: a plain wall now (the tower moved to the Courtyard).
            const float north = 133.25f;
            WallRun(geo, "Cap_Wall_N_Lower", new Vector3(-4f, 0f, north), new Vector3(12f, 0f, north), All("Wall_4m"));
            WallRun(geo, "Cap_Wall_N_Middle", new Vector3(-4f, 4f, north), new Vector3(12f, 4f, north), All("Wall_4m_Plaster"));
            WallRun(geo, "Cap_Wall_N_Upper", new Vector3(-4f, 8f, north), new Vector3(12f, 8f, north), All("Wall_Window_4m"));

            foreach (float x in new[] { -4.25f, 12.25f })
            foreach (float z in new[] { 119.25f, 133.25f })
            for (int course = z > 120f ? 0 : 2; course < 3; course++)
                Module(geo, "Pillar_4m", new Vector3(x, 4f * course, z), 0f);

            Box(geo, "Ceiling_Capacitor", new Vector3(4f, 12.15f, 126.25f), new Vector3(16.5f, 0.3f, 14f), "Wood");
            Box(geo, "Roof_Capacitor", new Vector3(4f, 12.5f, 126.25f), new Vector3(17.5f, 0.4f, 15f), "Roof");
        }

        // A walkable stone step through a door module (the module itself is not walkable).
        private static void Threshold(Transform geo, string name, Vector3 doorBottom) =>
            Floor(geo, name, doorBottom + new Vector3(0f, -0.5f, 0f), new Vector3(2.5f, 1f, 0.5f), "Stone");

        private static void PlaceMarkers(Transform markers)
        {
            Marker(markers, "Checkpoint_Lab", new Vector3(10f, 0f, 99.5f), 0f, MarkerColor.Green);

            // West loop: past the fuse box and the west coil. East loop: along the machine cabinets and the east
            // coil. Both start at the far (north) end, away from the entrance checkpoint.
            Route(markers, "PatrolRoute_LabWest", new Vector3(-5f, 0f, 113.5f), new Vector3(-5f, 0f, 106.5f),
                new Vector3(1.5f, 0f, 104f), new Vector3(1f, 0f, 116f));
            Route(markers, "PatrolRoute_LabEast", new Vector3(13f, 0f, 114f), new Vector3(13f, 0f, 105.5f),
                new Vector3(6.5f, 0f, 105.5f), new Vector3(6.5f, 0f, 115.5f));
            // Capacitor keeper: around the capacitor platform.
            Route(markers, "PatrolRoute_Capacitor", new Vector3(9.5f, 0f, 131.5f), new Vector3(-1.5f, 0f, 131.5f),
                new Vector3(-1.5f, 0f, 122f), new Vector3(9.5f, 0f, 122f));
        }

        private static void Route(Transform markers, string name, params Vector3[] points)
        {
            Transform route = Group(markers, name);
            for (int i = 0; i < points.Length; i++) Marker(route, $"Waypoint_{i}", points[i], 0f, MarkerColor.Yellow);
        }
    }
}
