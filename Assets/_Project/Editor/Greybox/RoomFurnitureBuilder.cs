// Furniture of the main block's rooms (REDESIGN_PLAN §4 and §6, phase R3), called by MainBlockBuilder:
//   Dormitory    : two iron bunk beds, trunks, a study desk with a chair, a small blackboard. The wardrobe with
//                  AXIOM's cloak is a gameplay object (MainBlockGameplayBuilder); the floor in front of it stays free.
//   Lenz's office: left in a hurry an hour ago: the fire still burns, his chair is knocked over, papers on the floor.
//   Vale's office: tidy; filing cabinets and a cabinet of glowing radium samples.
//   Meeting room : the long table with ten chairs under two chandeliers, the HELIOS map between two Concordat banners.
// Doors, patrol points, civilian routes and safe points are kept clear (step 3 and 17 check the NavMesh paths).
using UnityEngine;
using static Axiom.EditorTools.Furnish;

namespace Axiom.EditorTools
{
    public static class RoomFurnitureBuilder
    {
        private static readonly Vector3 Desk = new Vector3(1.8f, 0.8f, 0.9f), Chair = new Vector3(0.46f, 1f, 0.5f),
            Shelf = new Vector3(2.6f, 3f, 0.6f), Fireplace = new Vector3(2f, 1.5f, 0.6f), Cabinet = new Vector3(0.5f, 1.4f, 0.6f),
            Case = new Vector3(1.5f, 1.8f, 0.6f), Bench = new Vector3(2f, 0.9f, 0.5f), Bust = new Vector3(0.5f, 1.75f, 0.5f),
            Globe = new Vector3(0.6f, 1.1f, 0.6f), Trunk = new Vector3(0.85f, 0.5f, 0.52f), Radiator = new Vector3(1f, 0.65f, 0.2f);

        public static void Build(Transform geo)
        {
            BuildDormitory(Group(geo, "Furniture_Dormitory"));
            BuildLenzOffice(Group(geo, "Furniture_LenzOffice"));
            BuildValeOffice(Group(geo, "Furniture_ValeOffice"));
            BuildMeetingRoom(Group(geo, "Furniture_MeetingRoom"));
        }

        // x 4.25..12.25, z -8.75..-0.25; door in the east wall at z -4.5, wardrobe on the west wall at z -3.
        private static void BuildDormitory(Transform g)
        {
            var bunk = new Vector3(2f, 1.8f, 1f);
            AgainstWall(g, "PROP_BunkBed", bunk, new Vector3(5.7f, 0.8f, -5f), Vector3.back);
            AgainstWall(g, "PROP_BunkBed", bunk, new Vector3(8.7f, 0.8f, -5f), Vector3.back);
            AgainstWall(g, "PROP_Trunk", Trunk, new Vector3(11.2f, 0.8f, -5f), Vector3.back);
            Stand(g, "PROP_Trunk", Trunk, new Vector3(7.2f, 0f, -6.6f), 12f);
            AgainstWall(g, "PROP_ReadingDesk", new Vector3(2.4f, 0.8f, 1.2f), new Vector3(9.4f, 0.8f, -4f), Vector3.forward, fit: true);
            Stand(g, "PROP_Chair_Wood", Chair, new Vector3(9.2f, 0f, -2.05f), 8f);
            PropKit.OnWall(g, "PROP_Chalkboard_Small", new Vector3(6.3f, 1.2f, -4f), Vector3.forward);
            Flat(g, "PROP_Carpet_Runner", new Vector3(8.6f, 0f, -4.4f), 90f);
        }

        // x 16.75..26.25, z 12..20.25; door in the west wall at z 16.
        private static void BuildLenzOffice(Transform g)
        {
            AgainstWall(g, "PROP_Fireplace", Fireplace, new Vector3(23f, 0.8f, 16f), Vector3.right);
            PropKit.OnWall(g, "PROP_Portrait_0", new Vector3(23f, 2.05f, 16f), Vector3.right);
            AgainstWall(g, "PROP_Bookshelf", Shelf, new Vector3(19.6f, 0.8f, 16f), Vector3.back, fit: true);
            AgainstWall(g, "PROP_Bookshelf", Shelf, new Vector3(22.6f, 0.8f, 16f), Vector3.back, fit: true);
            Stand(g, "PROP_ProfessorDesk", Desk, new Vector3(22.6f, 0f, 16f), -90f);
            Stand(g, "PROP_Chair_Wood", Chair, new Vector3(21f, 0f, 15.2f), 62f);
            Stand(g, "PROP_Globe_Stand", Globe, new Vector3(18f, 0f, 19.2f), 30f);
            AgainstWall(g, "PROP_FilingCabinet", Cabinet, new Vector3(24.8f, 0.8f, 17.5f), Vector3.forward);
            PropKit.OnWall(g, "PROP_Chalkboard_Small", new Vector3(21f, 1.2f, 18f), Vector3.forward);
            Flat(g, "PROP_Carpet_Runner", new Vector3(20f, 0f, 16f), 90f);
            Flat(g, "PROP_LoosePapers", new Vector3(20.9f, 0.01f, 17.3f), 20f);
            Flat(g, "PROP_LoosePapers", new Vector3(23.7f, 0f, 14.6f), 130f);
            // Knocked over backwards when they took him.
            GameObject fallen = PropKit.Place(g, "PROP_Chair_Wood", new Vector3(23.75f, 0.24f, 17.3f));
            if (fallen != null) fallen.transform.localRotation = Quaternion.Euler(0f, 35f, 0f) * Quaternion.Euler(-96f, 0f, 0f);
        }

        // x 16.75..26.25, z 4..12; door in the west wall at z 8.
        private static void BuildValeOffice(Transform g)
        {
            AgainstWall(g, "PROP_Vitrine_Radium", Case, new Vector3(23f, 0.8f, 10.3f), Vector3.right);
            PropKit.OnWall(g, "PROP_Portrait_7", new Vector3(23f, 1.8f, 7.9f), Vector3.right);
            foreach (float z in new[] { 4.9f, 5.5f })
                AgainstWall(g, "PROP_FilingCabinet", Cabinet, new Vector3(23f, 0.8f, z), Vector3.right);
            AgainstWall(g, "PROP_Bookshelf", Shelf, new Vector3(19.6f, 0.8f, 8f), Vector3.back, fit: true);
            AgainstWall(g, "PROP_Bookshelf", Shelf, new Vector3(22.6f, 0.8f, 8f), Vector3.back, fit: true);
            Stand(g, "PROP_ProfessorDesk", Desk, new Vector3(22.6f, 0f, 8f), -90f);
            PropKit.Place(g, "PROP_Chair_Wood", new Vector3(23.8f, 0f, 8f), -90f); // Prof. Vale sits here: no collider
            Stand(g, "PROP_Chair_Wood", Chair, new Vector3(21f, 0f, 8.7f), 100f);
            PropKit.OnWall(g, "PROP_Chalkboard_Small", new Vector3(21.5f, 1.2f, 9.5f), Vector3.forward);
            AgainstWall(g, "PROP_Radiator", Radiator, new Vector3(18.8f, 0.8f, 9.5f), Vector3.forward);
            Flat(g, "PROP_Carpet_Runner", new Vector3(20f, 0f, 8f), 90f);
        }

        // x 16.75..32.25, z -12.25..4; door in the west wall at z -6. The officer stands at x 24, z -7.2 (GuardCast).
        private static void BuildMeetingRoom(Transform g)
        {
            const float tableZ = -4.25f;
            Stand(g, "PROP_MeetingTable_Long", new Vector3(6f, 0.8f, 1.4f), new Vector3(25f, 0f, tableZ), 0f);
            foreach (float x in new[] { 22.9f, 24.3f, 25.7f, 27.1f })
            {
                Stand(g, "PROP_Chair_Wood", Chair, new Vector3(x, 0f, tableZ - 1.1f), x * 7f % 12f - 6f);
                Stand(g, "PROP_Chair_Wood", Chair, new Vector3(x, 0f, tableZ + 1.1f), 180f + x * 5f % 12f - 6f);
            }
            Stand(g, "PROP_Chair_Wood", Chair, new Vector3(21.5f, 0f, tableZ), 90f);
            Stand(g, "PROP_Chair_Wood", Chair, new Vector3(28.5f, 0f, tableZ), -90f);
            foreach (float x in new[] { 23f, 27f }) Flat(g, "PROP_Carpet_Runner", new Vector3(x, 0f, tableZ), 90f);

            PropKit.OnWall(g, "PROP_WallMap", new Vector3(29f, 1.3f, -4f), Vector3.right);
            foreach (float z in new[] { -7.4f, -0.6f }) PropKit.OnWall(g, "PROP_Banner", new Vector3(29f, 0.75f, z), Vector3.right);

            // North wall: the fireplace, portraits and a bench; the globe by the fire.
            AgainstWall(g, "PROP_Fireplace", Fireplace, new Vector3(28.6f, 0.8f, 0f), Vector3.forward);
            PropKit.OnWall(g, "PROP_Portrait_3", new Vector3(28.6f, 2.05f, 0f), Vector3.forward);
            PropKit.OnWall(g, "PROP_Portrait_1", new Vector3(20.3f, 1.8f, 0f), Vector3.forward);
            PropKit.OnWall(g, "PROP_Portrait_4", new Vector3(23.4f, 1.8f, 0f), Vector3.forward);
            AgainstWall(g, "PROP_Bench_Corridor", Bench, new Vector3(21.9f, 0.8f, 0f), Vector3.forward);
            Stand(g, "PROP_Globe_Stand", Globe, new Vector3(25.9f, 0f, 3.2f), 200f);

            // South wall: instruments in a glass case between two portraits, radiators below them.
            AgainstWall(g, "PROP_DisplayCase", Case, new Vector3(25f, 0.8f, -9f), Vector3.back);
            foreach (float x in new[] { 21.5f, 28.5f })
            {
                PropKit.OnWall(g, x < 25f ? "PROP_Portrait_2" : "PROP_Portrait_6", new Vector3(x, 1.8f, -9f), Vector3.back);
                AgainstWall(g, "PROP_Radiator", Radiator, new Vector3(x, 0.8f, -9f), Vector3.back);
            }
            Stand(g, "PROP_Bust_Plinth", Bust, new Vector3(17.7f, 0f, -11.3f), 45f);
        }
    }
}
