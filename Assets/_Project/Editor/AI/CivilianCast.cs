// Who the civilians are and where they spend the evening (data for setup step 17, CivilianSetupTool; REDESIGN_PLAN §7,
// §8.3). Every civilian walks between his points, waits at each and looks at what he does there (LookAts). Somebody with a
// single point stays at it: Clara, and the professors, who have a pose (NpcPose): Hale and Marsh talk across the meeting table,
// Vale sits behind her desk.
using System.Collections.Generic;
using Axiom.AI;
using Axiom.AI.Civilian;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class CivilianCast
    {
        public enum Look { StudentNavy, StudentBurgundy, GirlNavy, GirlBurgundy, Clara, Janitor, Vale, Hale, Marsh }

        public readonly struct Spec
        {
            public readonly string Name, Zone;
            public readonly Look Look;
            public readonly Vector3[] Points, LookAts;
            public readonly float[] Waits;
            public readonly NpcPose.Pose Pose;

            public Spec(string name, string zone, Look look, Vector3[] points, Vector3[] lookAts, float[] waits, NpcPose.Pose pose = NpcPose.Pose.Stand)
            {
                Name = name;
                Zone = zone;
                Look = look;
                Points = points;
                LookAts = lookAts;
                Waits = waits;
                Pose = pose;
            }
        }

        private static readonly string Amphi = AmphitheatreBuilder.RootName, Library = LibraryBuilder.RootName,
            MainBlock = MainBlockBuilder.RootName;
        private static readonly Vector3 Board = new Vector3(0f, -1f, 0f); // before All: static fields start in order

        public static readonly Spec[] All =
        {
            // In the rows and in front of them they look at the blackboard, at the back down into the hall.
            Student("Student_Amphi_0", Look.StudentNavy, Amphi, At(-8f, -2f, 7.2f), Board, 10f, At(-6f, -2.5f, 4f), Board, 5f),
            Student("Student_Amphi_1", Look.GirlBurgundy, Amphi, At(4f, -2f, 7.2f), Board, 9f, At(5f, -2.5f, 3.5f), Board, 6f),
            Student("Student_Amphi_2", Look.StudentBurgundy, Amphi, At(-3f, -1.5f, 9.2f), Board, 12f, At(-1.5f, -2.5f, 4.5f), Board, 5f),
            Student("Student_Amphi_3", Look.StudentNavy, Amphi, At(3f, -1f, 11.2f), Board, 10f, At(8f, 0f, 18f), At(4f, -1f, 10f), 6f),
            Student("Student_Amphi_4", Look.StudentBurgundy, Amphi, At(-7f, -0.5f, 13.2f), Board, 8f, At(-9f, 0f, 18f), At(-4f, -1f, 10f), 6f),
            Student("Student_Amphi_5", Look.StudentNavy, Amphi, At(7f, -0.5f, 13.2f), Board, 11f, At(2.5f, 0f, 18.5f), At(0f, -1f, 10f), 5f),
            // Clara sits two places from Lucian and speaks to him at the end of the prologue; she stays there.
            Stays("Clara", Amphi, Look.Clara, At(-7.7f, -1f, 11.2f), At(-5.5f, -1f, 11.2f)),

            // A desk to read at, then a shelf: with their backs to the aisle, as readers stand.
            Student("Student_Library_Desk", Look.StudentNavy, Library, At(-7f, 0f, 63.5f), At(-7f, 0f, 62f), 8f, At(-7f, 0f, 67.5f), At(-9f, 0f, 67.5f), 5f),
            Student("Student_Library_Shelves", Look.StudentBurgundy, Library, At(7f, 0f, 73.5f), At(7f, 0f, 72f), 8f, At(7f, 0f, 77.5f), At(9f, 0f, 77.5f), 5f),
            Student("Student_Library_Gallery", Look.GirlNavy, Library, At(13.3f, 4f, 72.7f), At(15.7f, 4f, 72.7f), 7f, At(13.3f, 4f, 76.8f), At(15.7f, 4f, 76.8f), 6f),
            Student("Student_Library_Reading", Look.GirlBurgundy, Library, At(7f, 0f, 63.5f), At(7f, 0f, 62f), 14f, At(7f, 0f, 60.4f), At(7f, 0f, 62f), 6f),
            new Spec("Janitor_Library", Library, Look.Janitor,
                new[] { At(3f, 0f, 64.5f), At(3f, 0f, 79f), At(-3f, 0f, 79f), At(-3f, 0f, 64.5f) },
                new[] { At(5f, 0f, 65.5f), At(5f, 0f, 78f), At(-5f, 0f, 78f), At(-5f, 0f, 65.5f) },
                new[] { 3f, 3f, 3f, 3f }),

            Stays("Prof_Hale", MainBlock, Look.Hale, At(22.4f, 0f, -6.9f), At(25.6f, 0f, -1.7f), NpcPose.Pose.Talk),
            Stays("Prof_Marsh", MainBlock, Look.Marsh, At(25.6f, 0f, -1.7f), At(22.4f, 0f, -6.9f), NpcPose.Pose.Talk),
            Stays("Prof_Vale", MainBlock, Look.Vale, At(23.8f, 0f, 8f), At(20f, 0f, 8f), NpcPose.Pose.Sit),
        };

        public static readonly Dictionary<string, Vector3[]> SafePoints = new Dictionary<string, Vector3[]>
        {
            { Amphi, new[] { new Vector3(-10.5f, -2.5f, 1.5f), new Vector3(10.5f, -2.5f, 1.5f), new Vector3(-11f, 0f, 19f), new Vector3(11f, 0f, 19f) } },
            { Library, new[] { new Vector3(-11f, 0f, 58.5f), new Vector3(11f, 0f, 58.5f), new Vector3(-13.5f, 0f, 72.5f),
                new Vector3(13.5f, 0f, 76.5f), new Vector3(-14f, LibraryBuilder.GalleryHeight, 80f) } },
            // The corners of the meeting room, behind Prof. Vale's desk, and both ends of the corridors.
            { MainBlock, new[] { new Vector3(31f, 0f, -11f), new Vector3(31f, 0f, 3f), new Vector3(18f, 0f, 3f), new Vector3(24.6f, 0f, 10.9f),
                new Vector3(14.5f, 0f, -11f), new Vector3(30.5f, 0f, 22.5f) } },
        };

        public static readonly Dictionary<string, string[]> ZoneGuards = new Dictionary<string, string[]>
        {
            { Amphi, new string[0] },
            { Library, new[] { "Guard_Library_Hall", GuardSetupTool.ArchivistName } },
            { MainBlock, new[] { GuardSetupTool.MeetingOfficerName, "Guard_EastCorridor" } },
        };

        // The clothes and the body of each look, and the role (its profile: how he reacts).
        public static (CharacterModelKit.CharacterLook body, System.Action<Animator> dress, CivilianRole role) Wardrobe(Look look) => look switch
        {
            Look.StudentBurgundy => (CharacterModelKit.Student, a => CostumeLooks.DressStudent(a, 1), CivilianRole.Student),
            Look.GirlNavy => (CharacterModelKit.Girl, FacultyLooks.DressGirlNavy, CivilianRole.Student),
            Look.GirlBurgundy => (CharacterModelKit.Girl, FacultyLooks.DressGirlBurgundy, CivilianRole.Student),
            Look.Clara => (CharacterModelKit.Girl, FacultyLooks.DressClara, CivilianRole.Student),
            Look.Janitor => (CharacterModelKit.Janitor, a => CostumeLooks.DressJanitor(a), CivilianRole.Janitor),
            Look.Vale => (CharacterModelKit.Vale, FacultyLooks.DressVale, CivilianRole.Professor),
            Look.Hale => (CharacterModelKit.Professor, FacultyLooks.DressHale, CivilianRole.Professor),
            Look.Marsh => (CharacterModelKit.Professor, FacultyLooks.DressMarsh, CivilianRole.Professor),
            _ => (CharacterModelKit.Student, a => CostumeLooks.DressStudent(a, 0), CivilianRole.Student),
        };

        private static Vector3 At(float x, float y, float z) => new Vector3(x, y, z);

        // Two places, with what he looks at and how long he stays at each.
        private static Spec Student(string name, Look look, string zone, Vector3 a, Vector3 lookA, float waitA, Vector3 b, Vector3 lookB, float waitB) =>
            new Spec(name, zone, look, new[] { a, b }, new[] { lookA, lookB }, new[] { waitA, waitB });

        private static Spec Stays(string name, string zone, Look look, Vector3 place, Vector3 lookAt, NpcPose.Pose pose = NpcPose.Pose.Stand) =>
            new Spec(name, zone, look, new[] { place }, new[] { lookAt }, new[] { 0f }, pose);
    }
}
