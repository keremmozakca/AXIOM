// Zone 1b — the Academy's main block around Lecture Hall A (the Amphitheatre), REDESIGN_PLAN §4. Ground floor only
// is walkable; the three storeys show on the outside. R2: the Courtyard facade's two lower storeys are tall brick
// lancet windows; buttresses, cornice, balustrade, the central tower with its rose window and spire, the end
// pediments, the corridor vaults and wainscot come from MainBlockOrnaments.
//   Grand Corridor (x -32..32, z 20.5..26.5): along the Courtyard. North wall = the 3-storey cathedral facade with a
//     barred central gate; west end = the west door (opens once Lucian wears the mask) out to the open-air theatre.
//   East corridor (x 12..16.5, z -12..20.5): south from the Grand Corridor, past Lenz's office, Prof. Vale's office
//     and the faculty meeting room (east side) to Lucian's dormitory room (west side, behind Lecture Hall A).
//   West wing and the rest of the block: closed (facade only).
// Positions are local to the zone root (= world). The Amphitheatre's own walls close the corridor on its side.
using UnityEngine;
using static Axiom.EditorTools.GreyboxKit;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class MainBlockBuilder
    {
        public const string RootName = "Zone1b_MainBlock";
        public static readonly Vector3 WestDoor = new Vector3(-32.25f, 0f, 23.5f);
        public static readonly Vector3 DormDoor = new Vector3(12.25f, 0f, -4.5f);
        public static readonly Vector3 LenzOfficeDoor = new Vector3(16.75f, 0f, 16f);
        public static readonly Vector3 ValeOfficeDoor = new Vector3(16.75f, 0f, 8f);
        public static readonly Vector3 MeetingDoor = new Vector3(16.75f, 0f, -6f);
        public const float Facade = 26.5f;      // z of the Courtyard facade
        private const float West = -32.25f, East = 32.25f, South = -12.25f;
        private const float RoomCeiling = 4.15f, CorridorCeiling = 5.65f;

        public static void Build(Transform level) => BuildGeometry(Group(level, RootName));

        public static void BuildGeometry(Transform zone)
        {
            Transform geo = Group(zone, "Geometry");
            PlaceMarkers(Group(zone, "Markers")); // moved in place on every run, so references survive
            BuildOuterShell(geo);
            BuildGrandCorridor(geo);
            BuildEastWing(geo);
            MainBlockOrnaments.BuildFacade(geo);
            MainBlockOrnaments.BuildInteriors(geo, CorridorCeiling);
            RoomFurnitureBuilder.Build(geo);     // R3: after the walls, most pieces find their wall with a ray
            CorridorFurnitureBuilder.Build(geo);
        }

        // Three storeys on every side; the courtyard (north) side has the barred central gate on the ground floor.
        private static void BuildOuterShell(Transform geo)
        {
            for (int c = 0; c < 3; c++)
            {
                Vector3 up = Vector3.up * (4f * c);
                if (c == 0)
                {
                    // Two storeys at once: tall lancet windows, and the 8 m gate in the middle.
                    WallRun(geo, "Facade_N_01_W", new Vector3(West, 0f, Facade), new Vector3(-2f, 0f, Facade), All("Wall_TallWindow_4x8"));
                    Module(geo, "Wall_Gate_4m", new Vector3(0f, 0f, Facade), 0f, null, "Facade_N_Gate");
                    WallRun(geo, "Facade_N_01_E", new Vector3(2f, 0f, Facade), new Vector3(East, 0f, Facade), All("Wall_TallWindow_4x8"));
                }
                else if (c == 2) WallRun(geo, "Facade_N_2", new Vector3(West, 0f, Facade) + up, new Vector3(East, 0f, Facade) + up, All("Wall_Window_4m"));
                WallRun(geo, $"Facade_S_{c}", new Vector3(West, 0f, South) + up, new Vector3(East, 0f, South) + up, All(c == 0 ? "Wall_4m" : "Wall_Window_4m"));
                WallRun(geo, $"Facade_E_{c}", new Vector3(East, 0f, South) + up, new Vector3(East, 0f, Facade) + up, All(c == 0 ? "Wall_4m" : "Wall_Window_4m"));
                if (c > 0) WallRun(geo, $"Facade_W_{c}", new Vector3(West, 0f, South) + up, new Vector3(West, 0f, Facade) + up, All("Wall_Window_4m"));
                foreach (float x in new[] { West, East })
                foreach (float z in new[] { South, Facade })
                    Module(geo, "Pillar_4m", new Vector3(x, 4f * c, z), 0f);
            }
            // West side, ground floor: the west door (its barrier is a ZoneGate from the gameplay step).
            WallRun(geo, "Facade_W_0_S", new Vector3(West, 0f, South), new Vector3(West, 0f, WestDoor.z - 2f), All("Wall_Window_4m"));
            Module(geo, "Wall_Door_4m", WestDoor, 90f, null, "Facade_W_Door");
            Box(geo, "Facade_W_0_N", new Vector3(West, 2f, WestDoor.z + 2.5f), new Vector3(0.5f, 4f, 1f), "Stone");
            Floor(geo, "WestDoor_Threshold", WestDoor + new Vector3(0f, -0.5f, 0f), new Vector3(1f, 1f, 2.5f), "Stone");

            Box(geo, "Gate_Barred", new Vector3(0f, 1.8f, Facade), new Vector3(3.8f, 3.6f, 0.3f), "Concordat"); // never opens
            Box(geo, "Roof_Block", new Vector3(0f, 12.2f, (South + Facade) * 0.5f), new Vector3(64.5f, 0.4f, Facade - South), "Roof");
        }

        private static void BuildGrandCorridor(Transform geo)
        {
            Floor(geo, "Floor_GrandCorridor", new Vector3(0f, -0.5f, 23.5f), new Vector3(64.5f, 1f, 6f), "Parquet");
            for (int c = 0; c < 2; c++)
            {
                Vector3 up = Vector3.up * (4f * c);
                var walls = c == 0 ? MainBlockOrnaments.Wainscot : All("Wall_4m_Plaster");
                WallRun(geo, $"GC_S_W_{c}", new Vector3(West, 0f, 20.25f) + up, new Vector3(-12.5f, 0f, 20.25f) + up, walls);
                WallRun(geo, $"GC_S_E_{c}", new Vector3(16.5f, 0f, 20.25f) + up, new Vector3(East, 0f, 20.25f) + up, walls);
            }
            WallRun(geo, "GC_W_Upper", new Vector3(West, 4f, 20.5f), new Vector3(West, 4f, Facade), All("Wall_4m"));
            Box(geo, "Ceiling_GrandCorridor", new Vector3(0f, CorridorCeiling, 23.5f), new Vector3(64.5f, 0.3f, 6.5f), "Wood");
        }

        private static void BuildEastWing(Transform geo)
        {
            // East corridor and its walls: the Amphitheatre's wall on the west side for z 0..20.
            Floor(geo, "Floor_EastCorridor", new Vector3(14.35f, -0.5f, 4.1f), new Vector3(4.3f, 1f, 32.7f), "Parquet"); // starts inside the lecture hall's wall
            for (int c = 0; c < 2; c++)
            {
                Vector3 up = Vector3.up * (4f * c);
                if (c == 0)
                {
                    WallRun(geo, "EC_W_0_S", new Vector3(12.25f, 0f, South), new Vector3(12.25f, 0f, DormDoor.z - 2f), MainBlockOrnaments.Wainscot);
                    Module(geo, "Wall_Door_4m_Plaster", DormDoor, 90f, null, "EC_W_DormDoor");
                    WallRun(geo, "EC_W_0_N", new Vector3(12.25f, 0f, DormDoor.z + 2f), new Vector3(12.25f, 0f, -0.25f), MainBlockOrnaments.Wainscot);
                    EastWallWithDoors(geo);
                }
                else
                {
                    WallRun(geo, "EC_W_1", new Vector3(12.25f, 4f, South), new Vector3(12.25f, 4f, -0.25f), All("Wall_4m_Plaster"));
                    WallRun(geo, "EC_E_1", new Vector3(16.75f, 4f, South), new Vector3(16.75f, 4f, 20.25f), All("Wall_4m_Plaster"));
                }
            }
            Box(geo, "Ceiling_EastCorridor", new Vector3(14.5f, CorridorCeiling, 4f), new Vector3(4.6f, 0.3f, 32.6f), "Wood");

            Room(geo, "Dorm", new Vector3(4.25f, 0f, -8.75f), new Vector3(12.25f, 0f, -0.25f), westWall: true, southWall: true, eastWall: false);
            Room(geo, "LenzOffice", new Vector3(16.75f, 0f, 12f), new Vector3(26.25f, 0f, 20.25f), westWall: false, southWall: true, eastWall: true);
            Room(geo, "ValeOffice", new Vector3(16.75f, 0f, 4f), new Vector3(26.25f, 0f, 12f), westWall: false, southWall: true, eastWall: true);
            Room(geo, "MeetingRoom", new Vector3(16.75f, 0f, South), new Vector3(East, 0f, 4f), westWall: false, southWall: false, eastWall: false);
            WallRun(geo, "MeetingRoom_N_E", new Vector3(26.25f, 0f, 4f), new Vector3(East, 0f, 4f), All("Wall_4m_Plaster"));
        }

        // The corridor's east wall with the three doors (Lenz's office, Prof. Vale's office, the meeting room).
        private static void EastWallWithDoors(Transform geo)
        {
            float[] doors = { MeetingDoor.z, ValeOfficeDoor.z, LenzOfficeDoor.z };
            float from = South;
            for (int i = 0; i < doors.Length; i++)
            {
                WallRun(geo, $"EC_E_0_{i}", new Vector3(16.75f, 0f, from), new Vector3(16.75f, 0f, doors[i] - 2f), MainBlockOrnaments.Wainscot);
                Module(geo, "Wall_Door_4m_Plaster", new Vector3(16.75f, 0f, doors[i]), 90f, null, $"EC_E_Door_{i}");
                // A walkable step through the door: the corridor floor ends at x 16.5, the rooms start at 16.75.
                Floor(geo, $"EC_E_Threshold_{i}", new Vector3(16.75f, -0.5f, doors[i]), new Vector3(1f, 1f, 2.5f), "Parquet");
                from = doors[i] + 2f;
            }
            WallRun(geo, "EC_E_0_End", new Vector3(16.75f, 0f, from), new Vector3(16.75f, 0f, 20.25f), MainBlockOrnaments.Wainscot);
        }

        // A room between two corners (min x/z, max x/z): parquet floor, the walls asked for (one course plus a plaster
        // course above), a ceiling at 4 m. Shared walls are built by the neighbour that owns them.
        private static void Room(Transform geo, string name, Vector3 min, Vector3 max, bool westWall, bool southWall, bool eastWall)
        {
            Vector3 centre = (min + max) * 0.5f;
            Vector3 size = max - min;
            Floor(geo, $"Floor_{name}", new Vector3(centre.x, -0.5f, centre.z), new Vector3(size.x, 1f, size.z), "Parquet");
            for (int c = 0; c < 2; c++)
            {
                Vector3 up = Vector3.up * (4f * c);
                if (westWall) WallRun(geo, $"{name}_W_{c}", new Vector3(min.x, 0f, min.z) + up, new Vector3(min.x, 0f, max.z) + up, All("Wall_4m_Plaster"));
                if (eastWall) WallRun(geo, $"{name}_E_{c}", new Vector3(max.x, 0f, min.z) + up, new Vector3(max.x, 0f, max.z) + up, All("Wall_4m_Plaster"));
                if (southWall) WallRun(geo, $"{name}_S_{c}", new Vector3(min.x, 0f, min.z) + up, new Vector3(max.x, 0f, min.z) + up, All("Wall_4m_Plaster"));
            }
            Box(geo, $"Ceiling_{name}", new Vector3(centre.x, RoomCeiling, centre.z), new Vector3(size.x + 0.3f, 0.3f, size.z + 0.3f), "Wood"); // ends inside the walls
        }

        private static void PlaceMarkers(Transform markers)
        {
            Marker(markers, "Checkpoint_Dorm", DormDoor + new Vector3(-2f, 0f, 0f), 90f, MarkerColor.Green);
            Marker(markers, "WardrobeSpot", new Vector3(4.9f, 0f, -3f), 90f, MarkerColor.Purple);
            Route(markers, "PatrolRoute_EastCorridor", new Vector3(14.5f, 0f, 18.5f), new Vector3(14.5f, 0f, -10.5f));
            Route(markers, "PatrolRoute_GrandCorridor", new Vector3(-28f, 0f, 23.5f), new Vector3(28f, 0f, 23.5f));
            Route(markers, "PatrolRoute_Meeting", new Vector3(30f, 0f, -5.5f), new Vector3(30f, 0f, -2.5f));
        }

        private static void Route(Transform markers, string name, params Vector3[] points)
        {
            Transform route = Group(markers, name);
            for (int i = 0; i < points.Length; i++) Marker(route, $"Waypoint_{i}", points[i], 0f, MarkerColor.Yellow);
        }
    }
}
