// Who the civilians are and where they spend the evening (data for setup step 17, CivilianSetupTool; REDESIGN_PLAN §7,
// §8.3). Every civilian walks between his points and waits at each; long waits keep the professors in place. The
// professors have a pose (NpcPose): Hale and Marsh talk at the meeting table, Vale sits behind her desk.
using System.Collections.Generic;
using Axiom.AI;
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
            public readonly Vector3[] Points;
            public readonly float[] Waits;
            public readonly NpcPose.Pose Pose;

            public Spec(string name, string zone, Look look, Vector3[] points, float[] waits, NpcPose.Pose pose = NpcPose.Pose.Stand)
            {
                Name = name;
                Zone = zone;
                Look = look;
                Points = points;
                Waits = waits;
                Pose = pose;
            }
        }

        private static readonly string Amphi = AmphitheatreBuilder.RootName, Library = LibraryBuilder.RootName,
            MainBlock = MainBlockBuilder.RootName;

        public static readonly Spec[] All =
        {
            Student("Student_Amphi_0", Look.StudentNavy, Amphi, new Vector3(-8f, -2f, 7.2f), new Vector3(-6f, -2.5f, 4f), 10f, 5f),
            Student("Student_Amphi_1", Look.GirlBurgundy, Amphi, new Vector3(4f, -2f, 7.2f), new Vector3(5f, -2.5f, 3.5f), 9f, 6f),
            Student("Student_Amphi_2", Look.StudentBurgundy, Amphi, new Vector3(-3f, -1.5f, 9.2f), new Vector3(-1.5f, -2.5f, 4.5f), 12f, 5f),
            Student("Student_Amphi_3", Look.StudentNavy, Amphi, new Vector3(3f, -1f, 11.2f), new Vector3(8f, 0f, 18f), 10f, 6f),
            Student("Student_Amphi_4", Look.StudentBurgundy, Amphi, new Vector3(-7f, -0.5f, 13.2f), new Vector3(-9f, 0f, 18f), 8f, 6f),
            Student("Student_Amphi_5", Look.StudentNavy, Amphi, new Vector3(7f, -0.5f, 13.2f), new Vector3(2.5f, 0f, 18.5f), 11f, 5f),
            // Clara sits two places from Lucian and speaks to him at the end of the prologue; she stays there.
            new Spec("Clara", Amphi, Look.Clara, new[] { new Vector3(-7.7f, -1f, 11.2f), new Vector3(-7.2f, -1f, 11.2f) }, new[] { 300f, 5f }),
            Student("Student_Library_Desk", Look.StudentNavy, Library, new Vector3(-7f, 0f, 63.5f), new Vector3(-7f, 0f, 67.5f), 8f, 5f),
            Student("Student_Library_Shelves", Look.StudentBurgundy, Library, new Vector3(7f, 0f, 73.5f), new Vector3(7f, 0f, 77.5f), 8f, 5f),
            Student("Student_Library_Gallery", Look.GirlNavy, Library, new Vector3(13.3f, 4f, 72.7f), new Vector3(13.3f, 4f, 76.8f), 7f, 6f),
            Student("Student_Library_Reading", Look.GirlBurgundy, Library, new Vector3(7f, 0f, 63.5f), new Vector3(7f, 0f, 60.4f), 14f, 6f),
            new Spec("Janitor_Library", Library, Look.Janitor,
                new[] { new Vector3(3f, 0f, 64.5f), new Vector3(3f, 0f, 79f), new Vector3(-3f, 0f, 79f), new Vector3(-3f, 0f, 64.5f) },
                new[] { 3f, 3f, 3f, 3f }),
            new Spec("Prof_Hale", MainBlock, Look.Hale, new[] { new Vector3(22.4f, 0f, -6.9f), new Vector3(22.7f, 0f, -6.3f) }, new[] { 300f, 20f }, NpcPose.Pose.Talk),
            new Spec("Prof_Marsh", MainBlock, Look.Marsh, new[] { new Vector3(25.6f, 0f, -1.7f), new Vector3(25.3f, 0f, -2.3f) }, new[] { 300f, 20f }, NpcPose.Pose.Talk),
            new Spec("Prof_Vale", MainBlock, Look.Vale, new[] { new Vector3(23.8f, 0f, 8f), new Vector3(23.5f, 0f, 8f) }, new[] { 900f, 0f }, NpcPose.Pose.Sit),
        };

        public static readonly Dictionary<string, Vector3[]> SafePoints = new Dictionary<string, Vector3[]>
        {
            { Amphi, new[] { new Vector3(-10.5f, -2.5f, 1.5f), new Vector3(10.5f, -2.5f, 1.5f), new Vector3(-11f, 0f, 19f), new Vector3(11f, 0f, 19f) } },
            { Library, new[] { new Vector3(-11f, 0f, 58.5f), new Vector3(11f, 0f, 58.5f), new Vector3(-13.5f, 0f, 72.5f),
                new Vector3(13.5f, 0f, 76.5f), new Vector3(-14f, LibraryBuilder.GalleryHeight, 80f) } },
            { MainBlock, new[] { new Vector3(31f, 0f, -11f), new Vector3(31f, 0f, 3f), new Vector3(18f, 0f, 3f) } },
        };

        public static readonly Dictionary<string, string[]> ZoneGuards = new Dictionary<string, string[]>
        {
            { Amphi, new string[0] },
            { Library, new[] { "Guard_Library_Hall", GuardSetupTool.ArchivistName } },
            { MainBlock, new[] { GuardSetupTool.MeetingOfficerName, "Guard_EastCorridor" } },
        };

        // The clothes and the body of each look, and whether it is a professor (calmer profile).
        public static (CharacterModelKit.CharacterLook body, System.Action<Animator> dress, bool professor) Wardrobe(Look look) => look switch
        {
            Look.StudentBurgundy => (CharacterModelKit.Student, a => CostumeLooks.DressStudent(a, 1), false),
            Look.GirlNavy => (CharacterModelKit.Girl, FacultyLooks.DressGirlNavy, false),
            Look.GirlBurgundy => (CharacterModelKit.Girl, FacultyLooks.DressGirlBurgundy, false),
            Look.Clara => (CharacterModelKit.Girl, FacultyLooks.DressClara, false),
            Look.Janitor => (CharacterModelKit.Janitor, a => CostumeLooks.DressJanitor(a), false),
            Look.Vale => (CharacterModelKit.Vale, FacultyLooks.DressVale, true),
            Look.Hale => (CharacterModelKit.Professor, FacultyLooks.DressHale, true),
            Look.Marsh => (CharacterModelKit.Professor, FacultyLooks.DressMarsh, true),
            _ => (CharacterModelKit.Student, a => CostumeLooks.DressStudent(a, 0), false),
        };

        private static Spec Student(string name, Look look, string zone, Vector3 a, Vector3 b, float waitA, float waitB) =>
            new Spec(name, zone, look, new[] { a, b }, new[] { waitA, waitB });
    }
}
