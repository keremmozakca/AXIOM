// The fifteen guards of the Academy: who stands or walks where, and what he watches there. GuardSetupTool (step 4) turns each
// entry into route markers under Level/<zone>/Markers and a guard under NPCs.
// Three duties (docs/INNOVATION_PLAN.md, I3), told apart by the stops:
//   Patrol : several stops, a round. Stop(position, seconds, what he looks at); 0 seconds = he only passes.
//   Post   : one stop; he stays there, looks around calmly and folds his arms now and then.
//   Escort : a post beside somebody, looking at the people he guards (the officer in the meeting room).
// Positions and look points are zone-local, which is world space everywhere but in the Clock Tower.
// A look point keeps the player in mind: a guard who watches the way in does it from far off, and every round has a stop
// where he turns his back.
using UnityEngine;
using GuardLook = Axiom.EditorTools.GuardPrefabBuilder.Look;

namespace Axiom.EditorTools
{
    public static class GuardCast
    {
        public readonly struct Stop
        {
            public readonly Vector3 Position;
            public readonly float WaitSeconds;
            public readonly Vector3? LookAt;

            public Stop(Vector3 position, float waitSeconds = 0f, Vector3? lookAt = null)
            {
                Position = position;
                WaitSeconds = waitSeconds;
                LookAt = lookAt;
            }
        }

        public readonly struct Spec
        {
            public readonly string Name;
            public readonly string Zone;
            public readonly string RouteName;
            public readonly GuardLook Look;
            public readonly Stop[] Stops;

            public Spec(string name, string zone, string routeName, GuardLook look, params Stop[] stops)
            {
                Name = name;
                Zone = zone;
                RouteName = routeName;
                Look = look;
                Stops = stops;
            }
        }

        public const string ArchivistName = "Guard_Library_Archivist"; // carries the archive key
        public const string LabWestName = "Guard_Lab_West";            // the two lab guards that answer the fuse box
        public const string LabEastName = "Guard_Lab_East";
        public const string MeetingOfficerName = "Guard_MeetingOfficer";

        private static readonly string Main = MainBlockBuilder.RootName, Yard = CourtyardBuilder.RootName,
            Library = LibraryBuilder.RootName, Lab = LabBuilder.RootName, Tower = TowerBuilder.RootName;
        private const float Up = LibraryBuilder.GalleryHeight, G1 = TowerBuilder.Gallery1;

        public static readonly Spec[] All =
        {
            // ----- Main block -----
            // He stops at the meeting-room door to listen, with his back to the dormitory door.
            new Spec("Guard_EastCorridor", Main, "PatrolRoute_EastCorridor", GuardLook.Helmet,
                new Stop(At(14.5f, 18.5f), 4f, At(16.75f, 16f)),                 // Lenz's sealed office
                new Stop(At(14.5f, -6f), 7f, MainBlockBuilder.MeetingDoor)),
            // Along the tall courtyard windows; he looks out of one on each way.
            new Spec("Guard_GrandCorridor", Main, "PatrolRoute_GrandCorridor", GuardLook.Lantern,
                new Stop(At(-28f, 23.5f), 3f, MainBlockBuilder.WestDoor),
                new Stop(At(-10f, 23.8f), 4f, At(-10f, 30f)),
                new Stop(At(28f, 23.5f), 3f, At(28f, 30f)),
                new Stop(At(12f, 23.8f), 4f, At(12f, 30f))),
            // Escort: beside Prof. Hale, looking across the table at Prof. Marsh.
            new Spec(MeetingOfficerName, Main, "PatrolRoute_Meeting", GuardLook.Officer,
                new Stop(At(24f, -7.2f), 0f, At(25.6f, -1.7f))),

            // ----- Theatre -----
            new Spec("Guard_Theatre", TheatreBuilder.RootName, "PatrolRoute_Theatre", GuardLook.Lantern,
                new Stop(At(-40f, 30f), 3f, At(-40f, 46f)),                      // the edge of the forest
                new Stop(At(-42f, 13f), 2f, At(-66f, 13f)),                      // down over the seats
                new Stop(new Vector3(-54f, TheatreBuilder.FloorY, 13f), 4f, new Vector3(-66f, TheatreBuilder.FloorY, 13f)),
                new Stop(At(-42f, 13f))),

            // ----- Courtyard -----
            new Spec("Guard_Courtyard_A", Yard, "PatrolRoute_A_West", GuardLook.Greatcoat,
                new Stop(At(-14f, 30f), 2f, At(0f, 27f)),                        // the barred main gate
                new Stop(At(-14f, 46f), 3f, At(0f, 54f)),                        // the Library gate
                new Stop(At(-6f, 48f)),
                new Stop(At(-6f, 36f), 2f, CourtyardBuilder.WestGate)),
            new Spec("Guard_Courtyard_B", Yard, "PatrolRoute_B_East", GuardLook.Greatcoat,
                new Stop(At(13f, 30f), 3f, At(0f, 27f)),
                new Stop(At(13f, 44f), 2f, At(31f, 38f)),                        // the Clock Tower
                new Stop(At(6f, 48f)),
                new Stop(At(6f, 36f), 2f, At(0f, 54f))),
            // Post near the gate winch; he watches the way to the Clock Tower and has the winch behind him.
            new Spec("Guard_Courtyard_Tower", Yard, "PatrolRoute_C_Tower", GuardLook.Greatcoat,
                new Stop(At(23.5f, 51f), 0f, At(30f, 36f))),

            // ----- Service Walk: the checkpoint post. He watches one end of the walk, then the other. -----
            new Spec("Guard_ServiceWalk", ServiceWalkBuilder.RootName, "PatrolRoute_ServiceWalk", GuardLook.Greatcoat,
                new Stop(At(22f, 91.2f), 6f, At(22f, 112f)),
                new Stop(At(24.5f, 84f), 7f, At(22f, 60f))),

            // ----- Library -----
            new Spec("Guard_Library_Hall", Library, "PatrolRoute_Hall", GuardLook.Helmet,
                new Stop(At(0f, 79.5f), 3f, At(0f, 60f)),                        // down the hall
                new Stop(At(10.5f, 69.5f), 2f, At(7f, 63.5f)),                   // the students at the desks
                new Stop(At(2.5f, 67f), 3f, At(-8f, 72f)),                       // the west shelves
                new Stop(At(-10.5f, 74.5f), 2f, At(-10f, 84.5f))),               // the archive door
            // Post with a short round on the north gallery. On the way east his back is turned to the west stairs.
            new Spec(ArchivistName, Library, "PatrolRoute_Gallery", GuardLook.Helmet,
                new Stop(new Vector3(-12f, Up, 82.5f), 6f, new Vector3(10f, Up, 82.5f)),
                new Stop(new Vector3(0f, Up, 82.5f), 5f, new Vector3(0f, Up, 70f))), // down into the hall

            // ----- Laboratory -----
            new Spec(LabWestName, Lab, "PatrolRoute_LabWest", GuardLook.Helmet,
                new Stop(At(-5f, 113.5f), 3f, At(-7.85f, 110f)),                 // the fuse box
                new Stop(At(-5f, 106.5f), 2f, At(10f, 104f)),
                new Stop(At(1.5f, 104f)),
                new Stop(At(1f, 116f), 3f, LabBuilder.PanelDoor)),
            new Spec(LabEastName, Lab, "PatrolRoute_LabEast", GuardLook.Helmet,
                new Stop(At(13f, 114f), 2f, LabBuilder.PanelDoor),
                new Stop(At(13f, 105.5f), 3f, At(0f, 108f)),
                new Stop(At(6.5f, 105.5f), 2f, At(6.5f, 116f)),
                new Stop(At(6.5f, 115.5f))),
            // Post behind the capacitor: he watches its gauges; its bulk stands between him and the console.
            new Spec("Guard_Lab_Capacitor", Lab, "PatrolRoute_Capacitor", GuardLook.Helmet,
                new Stop(At(-1.5f, 131.5f), 0f, At(4f, 127.5f))),

            // ----- Clock Tower (local coordinates) -----
            // Post outside, left of the tower door; round the other side of the tower the way in is open.
            new Spec("Guard_Tower_Ground", Tower, "PatrolRoute_TowerGround", GuardLook.Helmet,
                new Stop(At(0.5f, 131.2f), 0f, At(-6f, 127.5f))),
            new Spec("Guard_Tower_Gallery", Tower, "PatrolRoute_TowerGallery", GuardLook.Officer,
                new Stop(new Vector3(8f, G1, 146.5f), 2f, new Vector3(2f, G1, 139f)),
                new Stop(new Vector3(0f, G1, 147f), 4f, new Vector3(0.5f, G1, 149f)), // the HELIOS plans
                new Stop(new Vector3(8f, G1, 146.5f)),
                new Stop(new Vector3(8f, G1, 135.5f), 3f, new Vector3(3f, G1, 142f))),
        };

        private static Vector3 At(float x, float z) => new Vector3(x, 0f, z);
    }
}
