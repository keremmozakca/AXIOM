// SHOWCASE CIVILIANS — three answers of people without a weapon who see the mask: the student hides, the janitor tells a guard,
// the professors take cover while the officer draws. Filmed by ShowcaseRecorder.
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using UnityEngine;
using UnityEngine.AI;
using static Axiom.EditorTools.ShowcaseStage;

namespace Axiom.EditorTools
{
    public static class ShowcaseCivilians
    {
        private static readonly Vector3 Away = new Vector3(8f, 0f, -5f); // the dormitory

        private static float Flat(Vector3 a, Vector3 b) => PlayCheck.Flat(a - b).magnitude;

        public static async Awaitable Student(ShowcaseStage s)
        {
            // A student sees the mask: he freezes, runs and hides.
            await s.Academy();
            CivilianBrain student = s.Person("Student_Library_Desk");
            s.Senses.Labels = s.Senses.Paths = s.Senses.Noises = true;
            await s.Put(Away, 90f);
            Vector3 desk = new Vector3(-6.6f, 0f, 58.8f);
            await s.Quick(() => student.CurrentStateName == "Routine" && Flat(student.transform.position, desk) is > 5f and < 9f && student.GetComponent<NavMeshAgent>().velocity.magnitude > 0.5f &&
                Vector3.Angle(student.transform.forward, desk - student.transform.position) < 25f, 90f);
            await s.Put(desk, 0f);
            s.Film.Log.Civilian = student;
            s.Film.Start("civ.student");
            await s.Until(() => { s.LookAt(student.transform.position + Vector3.up); return student.CurrentStateName != "Routine"; }, 3f);
            if (student.CurrentStateName == "Routine") student.Notice(s.Player.position);
            await s.Sec(7f, () => s.LookAt(student.transform.position + Vector3.up));
            s.Film.Stop();
        }

        // The janitor runs to the nearest guard and shows him the way.
        public static async Awaitable Janitor(ShowcaseStage s)
        {
            await s.Academy();
            CivilianBrain janitor = s.Person("Janitor_Library");
            await s.Put(Away, 90f);
            s.Wake("Guard_Library_Hall");
            GuardBrain guard = s.Guard("Guard_Library_Hall");
            await s.Quick(() => janitor.CurrentStateName == "Routine" && janitor.transform.position.y < 1f && guard.transform.position.y < 1f &&
                Flat(janitor.transform.position, guard.transform.position) is > 7f and < 11f, 180f);
            s.Film.Log.Civilian = janitor;
            s.Film.Log.Guard = guard;
            s.Senses.Labels = s.Senses.Paths = s.Senses.Noises = s.Senses.Cones = true;
            Vector3 middle = (janitor.transform.position + guard.transform.position) * 0.5f;
            s.Film.Start("civ.janitor");
            s.Film.View = t =>
            {
                middle = Vector3.Lerp(middle, (janitor.transform.position + guard.transform.position) * 0.5f, 0.05f);
                return new CameraPlace(middle + new Vector3(3.5f, 6.5f, -6.5f), middle + Vector3.up * 0.6f, 58f);
            };
            await Sec(0.7f);
            janitor.Notice(new Vector3(10f, 0f, 58.5f));
            await s.Until(() => guard.CurrentStateName == "Investigate", 12f);
            await Sec(2.5f);
            s.Film.Stop();
        }

        // The professors take cover behind the table, the officer draws.
        public static async Awaitable Professors(ShowcaseStage s)
        {
            await s.Academy();
            await s.Put(Away, 90f);
            s.Senses.Labels = s.Senses.Paths = s.Senses.Noises = true;
            s.Wake(GuardCast.MeetingOfficerName, "Guard_EastCorridor");
            CivilianBrain hale = s.Person("Prof_Hale");
            await s.Quick(() => s.Guard("Guard_EastCorridor").transform.position.z > 8f, 60f);
            await s.Put(MainBlockBuilder.MeetingDoor + new Vector3(-1.2f, 0f, 0f), 90f);
            s.Film.Log.Civilian = hale;
            s.Film.Log.Guard = s.Guard(GuardCast.MeetingOfficerName);
            s.Film.Start("civ.professors");
            await s.GoTo(MainBlockBuilder.MeetingDoor + new Vector3(1.4f, 0f, 0f), false, 3f, 0.4f);
            await s.Sec(6f, () => { s.Check.Heal(); s.LookAt(hale.transform.position + Vector3.up * 0.8f); });
            s.Film.Stop();
        }
    }
}
