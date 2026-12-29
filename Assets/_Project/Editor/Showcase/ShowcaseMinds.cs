// SHOWCASE MINDS — the scenes about the NPCs: sight and its formula, light and dark, hearing, chase and radio, a found body,
// the four Mesmer orders, and a value of a guard's profile that is changed while the game runs (on a copy, never on the asset).
using System.Linq;
using System.Reflection;
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Gadgets;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.LowLevel;
using static Axiom.EditorTools.ShowcaseStage;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public static class ShowcaseMinds
    {
        private static readonly Vector3 Away = new Vector3(8f, 0f, -5f); // the dormitory
        private static readonly string[] Yard = { "Guard_Courtyard_A", "Guard_Courtyard_B", "Guard_Courtyard_Tower" };

        private static float Flat(Vector3 a, Vector3 b) => PlayCheck.Flat(a - b).magnitude;

        private static void Hush(ShowcaseStage s, bool quiet)
        {
            foreach (CivilianBrain person in s.People) person.enabled = !quiet;
        }

        // At the corner of the two corridors: a wall blocks the three rays, then he steps out, then he hides again.
        public static async Awaitable Sight(ShowcaseStage s)
        {
            await s.Academy();
            Hush(s, true);
            s.Wake("Guard_GrandCorridor");
            GuardBrain guard = s.Guard("Guard_GrandCorridor");
            s.Film.Log.Guard = guard;
            s.Senses.Show(true);
            await s.Put(new Vector3(14.4f, 0f, 19f), 0f);
            await s.Quick(() => guard.Agent.velocity.x > 0.5f && guard.transform.position.x is > 0f and < 4f, 60f);
            s.Film.Second = t => new CameraPlace(new Vector3(18.5f, 4.6f, 25.4f), new Vector3(7f, 0.3f, 22.4f), 62f);
            Vector3 Eyes() => guard.transform.position + Vector3.up * 1.2f;
            s.Film.Start("ai.sight");
            s.Film.Second = t => new CameraPlace(new Vector3(18.5f, 4.6f, 25.4f), new Vector3(7f, 0.3f, 22.4f), 62f);
            await Sec(0.8f);
            await s.GoTo(new Vector3(13.7f, 0f, 22.7f), false, 5f, 0.35f);
            for (float t = 0f; t < 5f && guard.Suspicion.Value < 0.62f; t += 0.1f) await s.Sec(0.1f, () => s.LookAt(Eyes()));
            await s.GoTo(new Vector3(14.6f, 0f, 16.5f), true, 4f);
            await s.Check.Crouch(true);
            await s.Sec(6f, () => s.LookAt(new Vector3(14.4f, 1.2f, 23f)));
            s.Film.Stop();
        }

        // The same guard, twice: crouched in the dark between the shelves, then upright in the light of Lenz's desk.
        public static async Awaitable LightAndDark(ShowcaseStage s)
        {
            await s.Academy();
            Hush(s, true);
            s.Wake("Guard_Library_Hall");
            GuardBrain guard = s.Guard("Guard_Library_Hall");
            Transform body = guard.transform;
            s.Film.Log.Guard = guard;
            s.Senses.Show(true);
            s.Senses.LightBoxes = true;
            await s.Put(Away, 90f);
            await s.Quick(() => Flat(guard.Agent.destination, new Vector3(-10.5f, 0f, 74.5f)) < 1f && guard.Agent.velocity.magnitude > 0.5f, 60f);
            await s.Put(new Vector3(-7.2f, 0f, 66.6f), 10f, true);
            s.Film.Start("ai.dark");
            await s.Sec(8f, () => s.LookAt(body.position + Vector3.up));
            s.Film.Stop();
            await s.Put(Away, 90f);
            await s.Quick(() => Flat(body.position, new Vector3(0f, 0f, 79.5f)) < 0.6f, 90f);
            await s.Put(new Vector3(0f, 0f, 70.9f), 0f);
            s.Film.Start("ai.lit");
            await s.Sec(5f, () => { s.Check.Heal(); s.LookAt(body.position + Vector3.up); });
            s.Film.Stop();
        }

        // A resonator lands: the two guards who can hear it come, each to his own side of the place.
        public static async Awaitable Hearing(ShowcaseStage s)
        {
            await s.Academy();
            Hush(s, true);
            s.Wake(Yard);
            GuardBrain a = s.Guard(Yard[0]), b = s.Guard(Yard[1]);
            s.Senses.Show(true);
            await s.Put(Away, 90f);
            Vector3 lands = new Vector3(13f, 0f, 47f);
            await s.Quick(() => Flat(b.transform.position, lands) < 8f && Vector3.Angle(b.transform.forward, new Vector3(13f, 0f, 36f) - b.transform.position) > 80f, 120f);
            await s.Put(new Vector3(13f, 0f, 36f), 0f);
            s.Film.Log.Guard = b;
            CameraPlace from = new CameraPlace(new Vector3(-3f, 11f, 34f), new Vector3(14f, 0f, 47f), 56f), to = new CameraPlace(new Vector3(0f, 9f, 36f), new Vector3(14f, 0f, 48f), 52f);
            s.Film.Start("ai.hearing");
            s.Film.Second = t => CameraPlace.Between(from, to, t / 16f);
            s.Pad.Aim = true;
            await Sec(1.8f);
            await s.Fire();
            await Sec(0.7f);
            s.Pad.Aim = false;
            await s.GoTo(new Vector3(10f, 0f, 31f), true, 3f); // behind the hedge
            await s.Check.Crouch(true);
            await Sec(10f);
            s.Film.Stop();
            Debug.Log($"[SHOWCASE] hearing: {string.Join(", ", Yard.Select(n => s.Guard(n).CurrentStateName))}");
        }

        // Seen, radio call, chase, shots; then he is gone and they search in different places.
        public static async Awaitable Chase(ShowcaseStage s)
        {
            await s.Academy();
            Hush(s, true);
            await s.Put(Away, 90f);
            s.Wake(Yard);
            GuardBrain a = s.Guard(Yard[0]);
            s.Senses.Show(true);
            await s.Quick(() => Flat(a.transform.position, new Vector3(-6f, 0f, 48f)) < 1.5f, 120f);
            await s.Put(new Vector3(-3f, 0f, 36f), 340f);
            s.Film.Log.Guard = a;
            s.Film.Start("ai.chase");
            s.Film.Second = t => new CameraPlace(new Vector3(9f, 10f, 33f), new Vector3(-5f, 0f, 42f), 62f);
            await s.Until(() => { s.LookAt(a.transform.position + Vector3.up); return s.Check.Guards.Any(g => g.IsInCombat); }, 14f);
            await s.Sec(2.6f, () => s.LookAt(a.transform.position + Vector3.up));
            await s.Until(() => { s.Check.Heal(); s.Walk(new Vector3(-0.5f, 0f, -1f), true); return s.Player.position.z < 29.5f; }, 3f);
            await s.Until(() => { s.Check.Heal(); s.Walk(Vector3.left, true); return s.Player.position.x < -15f; }, 4f);
            s.Pad.Stop();
            s.Film.Stop();

            GuardBrain searcher = s.Check.Guards.FirstOrDefault(g => g.IsInCombat) ?? a;
            s.Film.Log.Guard = searcher;
            Vector3 lost = s.Player.position;
            await s.Put(Away, 90f);
            s.Film.Start("ai.search");
            s.Film.View = t => new CameraPlace(lost + new Vector3(12f, 13f, -2f + t * 0.3f), lost + new Vector3(3f, 0f, 8f), 60f);
            await Sec(15f);
            s.Film.Stop();
            Debug.Log($"[SHOWCASE] chase: {string.Join(", ", Yard.Select(n => s.Guard(n).CurrentStateName))}");
        }

        // A guard on his round finds a colleague on the floor.
        public static async Awaitable Body(ShowcaseStage s)
        {
            await s.Academy();
            GuardBrain walker = s.Guard("Guard_GrandCorridor");
            s.Wake("Guard_GrandCorridor");
            await s.Quick(() => walker.transform.position.x > 20f, 60f);
            await BodyHidingCheck.LayDown(s.Check, "Guard_Theatre", new Vector3(-4f, 0f, 23.2f), 90f, false);
            s.Wake("Guard_GrandCorridor", "Guard_EastCorridor");
            await s.Put(Away, 90f);
            s.Senses.Show(true);
            s.Senses.Who = g => g == walker;
            s.Film.Log.Guard = walker;
            await s.Quick(() => walker.Agent.velocity.x < -0.5f && walker.transform.position.x < 8f, 90f);
            s.Film.Start("ai.body");
            s.Film.View = t => new CameraPlace(new Vector3(-9f, 2.6f, 25.2f), new Vector3(-1f, 0.7f, 23.2f), 55f);
            await s.Until(() => !walker.IsCalm, 14f);
            await Sec(4f);
            s.Film.Stop();
        }

        // Four orders: sleep, search there, forget, open the door.
        public static async Awaitable Mesmer(ShowcaseStage s)
        {
            await s.Academy();
            Hush(s, true);
            var lens = s.Check.Health.GetComponent<MesmerLens>();
            GadgetData data = s.Check.Belt.Gadgets[2];
            s.Check.Belt.SelectIndex(2);

            GuardBrain guard = s.Guard("Guard_GrandCorridor");
            s.Film.Log.Guard = guard;
            s.Wake(guard.name);
            await s.InTheWay(guard.Agent, 7f, 11f);
            await Order(s, lens, guard.transform, "mes.sleep", 4.5f);
            Debug.Log($"[SHOWCASE] mesmer: asleep {guard.IsAsleep}");

            guard = s.Guard("Guard_Courtyard_A");
            s.Film.Log.Guard = guard;
            s.Wake(guard.name);
            await s.Put(Away, 90f);
            await s.InTheWay(guard.Agent, 7f, 9f);
            s.Pad.Aim = true;
            await Order(s, lens, guard.transform, "mes.search", 5f);
            s.Pad.Aim = false;
            Debug.Log($"[SHOWCASE] mesmer: search {guard.IsCommanded}");

            Hush(s, false);
            s.Wake();
            s.Check.Belt.AddCharges(data, 3);
            CivilianBrain student = s.Person("Student_Library_Shelves");
            await s.Put(Away, 90f);
            await s.Quick(() => student.CurrentStateName == "Routine", 60f);
            await s.InTheWay(student.GetComponent<NavMeshAgent>(), 3.5f, 1.5f);
            student.Notice(s.Player.position);
            s.Film.Log.Civilian = student;
            await Order(s, lens, student.transform, "mes.forget", 4.5f);
            s.Film.Log.Civilian = null;
            Debug.Log($"[SHOWCASE] mesmer: student {student.CurrentStateName}");

            Hush(s, true);
            s.SkipTo("TakeArchiveKey");
            guard = s.Guard("Guard_Library_Archivist");
            s.Film.Log.Guard = guard;
            s.Wake(guard.name);
            await s.Put(Away, 90f);
            await s.InTheWay(guard.Agent, 6.5f, 8f);
            await Order(s, lens, guard.transform, "mes.door", 4f);
            await s.Put(Away, 90f);
            await s.Quick(() => Flat(guard.transform.position, new Vector3(-10f, 0f, 83f)) < 3f && guard.transform.position.y < 1f, 60f);
            s.Film.Start("mes.door_opens");
            s.Film.View = t => new CameraPlace(new Vector3(-6.3f, 1.8f, 79.2f), new Vector3(-10f, 1.4f, 84.5f), 50f);
            await Sec(5f);
            s.Film.Stop();
        }

        private static async Awaitable Order(ShowcaseStage s, MesmerLens lens, Transform who, string clip, float seconds)
        {
            Vector3 Eyes() => who.position + Vector3.up * 1.4f;
            await s.Until(() => { s.LookAt(Eyes()); return lens.IsReady; }, 4f);
            s.Film.Start(clip);
            await s.Sec(1.1f, () => s.LookAt(Eyes()));
            await s.Press(GamepadButton.RightShoulder, 0.2f);
            await Sec(seconds - 1.3f);
            s.Film.Stop();
        }

        // One number of the profile decides what he sees: the angle and the range, changed while he walks.
        public static async Awaitable Tweak(ShowcaseStage s)
        {
            await s.Academy();
            Hush(s, true);
            GuardBrain guard = s.Guard("Guard_Courtyard_A");
            s.Wake(guard.name);
            await s.Put(Away, 90f);
            await s.Quick(() => guard.Agent.velocity.magnitude > 0.5f && guard.transform.position.x < -9f && guard.transform.position.z > 38f, 90f);
            GuardProfile copy = Object.Instantiate(guard.Profile);
            typeof(VisionSensor).GetField("profile", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(guard.Vision, copy);
            s.Senses.Cones = s.Senses.Labels = true;
            Vector3 at = guard.transform.position;
            float t0 = 0f;
            s.Film.Start("arch.tweak");
            s.Film.View = t => new CameraPlace(at + new Vector3(0f, 17f, -12f), at + new Vector3(0f, 0f, 1.5f), 58f);
            await s.Sec(10f, () =>
            {
                t0 += 1f / ShowcaseFilm.Rate;
                at = Vector3.Lerp(at, guard.transform.position + guard.transform.forward * 3f, 0.03f);
                copy.visionAngle = t0 < 2f ? 110f : t0 < 4f ? Mathf.Lerp(110f, 40f, (t0 - 2f) / 1.6f) : Mathf.Lerp(40f, 110f, (t0 - 4.4f) / 1.2f);
                copy.visionRange = t0 < 6f ? 16f : t0 < 7.8f ? Mathf.Lerp(16f, 7f, (t0 - 6f) / 1.5f) : Mathf.Lerp(7f, 16f, (t0 - 8f) / 1.2f);
                s.Film.Log.Extra = $",\"angle\":{copy.visionAngle:0},\"range\":{Mathf.RoundToInt(copy.visionRange)}";
            });
            s.Film.Stop();
            s.Film.Log.Extra = "";
        }
    }
}
