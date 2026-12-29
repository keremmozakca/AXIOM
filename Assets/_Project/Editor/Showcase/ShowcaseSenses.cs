// SHOWCASE SENSES — the guards' senses, drawn into the running game for the showcase film (like Gizmos, but in every camera):
//   cone       : what he sees (visionAngle, visionRange), cut off by walls; white -> yellow -> red with his suspicion,
//   blue sides : the weak side vision, orange ring : the near sense,
//   three rays : eye -> head, chest, feet of AXIOM; green = clear, red = a wall is in between (factor G),
//   rings      : a noise (cyan) or a radio call (magenta) as far as it reaches; a line from it along the NavMesh to everybody who heard it,
//   dotted way : the NavMeshAgent's path, and a label with the state over the head.
// Floors and LightBoxes draw the walkable floor and the boxes of LightZone. It only reads the game. Editor-only.
using System;
using System.Collections.Generic;
using System.Linq;
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Player;
using Axiom.World;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public sealed class ShowcaseSenses : IDisposable
    {
        private static readonly Color White = new Color(1f, 0.97f, 0.85f), Yellow = new Color(1f, 0.75f, 0.1f), Red = new Color(1f, 0.12f, 0.08f),
            Blue = new Color(0.25f, 0.55f, 1f), Orange = new Color(1f, 0.5f, 0.1f), Cyan = new Color(0.2f, 0.95f, 1f), Magenta = new Color(1f, 0.3f, 0.95f),
            Green = new Color(0.3f, 1f, 0.35f);
        private const float Floor = 0.07f, RingSeconds = 2.2f;

        private sealed class Ring
        {
            public Vector3 At;
            public float Radius, Start;
            public Color Colour;
            public List<Vector3[]> Ways = new List<Vector3[]>();
        }

        public bool Cones, Rays, Noises, Paths, Labels, Floors, LightBoxes, GameCamera;
        public Func<GuardBrain, bool> Who = g => g.enabled;

        private readonly ShowcaseInk ink = new ShowcaseInk();
        private readonly GuardBrain[] guards = Object.FindObjectsByType<GuardBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        private readonly CivilianBrain[] people = Object.FindObjectsByType<CivilianBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        private readonly StealthTarget target = Object.FindFirstObjectByType<StealthTarget>();
        private readonly List<Ring> rings = new List<Ring>();
        private readonly Dictionary<Component, TextMeshPro> labels = new Dictionary<Component, TextMeshPro>();
        private readonly LayerMask walls = LayerMask.GetMask("Environment", "VisionBlocker");
        private readonly Vector3[] points = new Vector3[StealthTarget.SightPointCount];
        private readonly NoiseEventChannel noises = ShowcaseLog.Channel<NoiseEventChannel>("NoiseChannel");
        private readonly GuardAlertChannel calls = ShowcaseLog.Channel<GuardAlertChannel>("GuardAlertChannel");

        public ShowcaseSenses()
        {
            noises.Raised += OnNoise;
            calls.Raised += OnCall;
        }

        public void Dispose()
        {
            noises.Raised -= OnNoise;
            calls.Raised -= OnCall;
            ink.Dispose();
            foreach (TextMeshPro label in labels.Values.Where(l => l != null)) Object.Destroy(label.gameObject);
        }

        public void Show(bool on) => Cones = Rays = Noises = Paths = Labels = on;

        // Called in every frame. camera: the lines and labels turn to it.
        public void Draw(Vector3 camera)
        {
            ink.Begin(camera);
            foreach (GuardBrain guard in guards)
            {
                bool shown = guard != null && guard.isActiveAndEnabled && Who(guard);
                Label(guard, shown && Labels, guard.CurrentStateName, guard.Suspicion.Value, camera);
                if (!shown || guard.IsUnconscious) continue;
                bool awake = !guard.IsStunned && !guard.IsCommanded;
                if (Cones && awake) Cone(guard);
                if (Rays && awake) Sight(guard);
                if (Paths) Way(guard.Agent, StateColour(guard.CurrentStateName));
            }
            foreach (CivilianBrain person in people)
            {
                bool near = person != null && person.isActiveAndEnabled && Vector3.Distance(person.transform.position, target.Position) < 22f;
                Label(person, near && Labels, person.CurrentStateName, 0f, camera);
                if (near && Paths && person.IsScared) Way(person.GetComponent<NavMeshAgent>(), Yellow);
            }
            if (Noises) DrawRings();
            if (Floors) DrawNavMesh();
            if (LightBoxes) foreach (LightZone zone in LightZone.All) ink.Box(zone.GetComponent<BoxCollider>(), new Color(1f, 0.72f, 0.2f));
            if (GameCamera && Camera.main != null) ink.Camera(Camera.main, 2.2f, Cyan);
            ink.End();
        }

        private void Cone(GuardBrain guard)
        {
            GuardProfile p = Profile(guard);
            Vector3 eye = guard.transform.position + Vector3.up * 1.6f, ground = guard.transform.position + Vector3.up * Floor;
            float half = p.visionAngle * 0.5f, u = guard.Suspicion.Value;
            Color colour = guard.IsInCombat ? Red : u < 0.3f ? Color.Lerp(White, Yellow, u / 0.3f) : Color.Lerp(Yellow, Red, (u - 0.3f) / 0.7f);
            Fan(guard, eye, ground, -half, half, guard.Vision.CurrentRange, colour, 0.42f);
            Fan(guard, eye, ground, -p.sideAngle, -half, p.sideRange, Blue, 0.3f);
            Fan(guard, eye, ground, half, p.sideAngle, p.sideRange, Blue, 0.3f);
            Fan(guard, eye, ground + Vector3.up * 0.02f, -p.nearAngle, p.nearAngle, p.nearRange, Orange, 0.45f, even: true);
        }

        private static GuardProfile Profile(GuardBrain guard) => (GuardProfile)typeof(VisionSensor)
            .GetField("profile", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(guard.Vision);

        // As bright as the distance factor of the formula: 1 - (d / range)²; a wall ends it.
        private void Fan(GuardBrain guard, Vector3 eye, Vector3 ground, float from, float to, float range, Color colour, float alpha, bool even = false)
        {
            const int Rings = 6;
            int steps = Mathf.Max(2, Mathf.CeilToInt((to - from) / 2.5f));
            var before = new Vector3[Rings + 1];
            var here = new Vector3[Rings + 1];
            var shades = new Color[Rings + 1];
            for (int i = 0; i <= Rings; i++) shades[i] = new Color(colour.r, colour.g, colour.b, even ? alpha : alpha * (1f - i * i / (float)(Rings * Rings)) + 0.05f);
            for (int s = 0; s <= steps; s++)
            {
                Vector3 way = Quaternion.Euler(0f, guard.transform.eulerAngles.y + Mathf.Lerp(from, to, s / (float)steps), 0f) * Vector3.forward;
                float free = Physics.Raycast(eye, way, out RaycastHit hit, range, walls, QueryTriggerInteraction.Ignore) ? hit.distance : range;
                for (int i = 0; i <= Rings; i++) here[i] = ground + way * Mathf.Min(free, range * i / Rings);
                if (s > 0)
                {
                    for (int i = 0; i < Rings; i++) ink.Quad(before[i], here[i], here[i + 1], before[i + 1], shades[i], shades[i + 1]);
                    ink.Line(before[Rings], here[Rings], new Color(colour.r, colour.g, colour.b, 0.8f), 0.03f);
                }
                (before, here) = (here, before);
            }
        }

        private void Sight(GuardBrain guard)
        {
            Vector3 eye = guard.transform.position + Vector3.up * 1.62f;
            GuardProfile p = Profile(guard);
            if (Vector3.Distance(eye, target.Position) > guard.Vision.CurrentRange || ShowcaseLog.SightAngle(guard.transform, target.Position) > p.sideAngle) return;
            target.GetSightPoints(points);
            foreach (Vector3 point in points)
            {
                bool blocked = Physics.Linecast(eye, point, out RaycastHit hit, walls, QueryTriggerInteraction.Ignore);
                ink.Line(eye, blocked ? hit.point : point, blocked ? Red : Green, 0.028f);
                ink.Dot(blocked ? hit.point : point, blocked ? Red : Green, 0.07f);
            }
        }

        private void Way(NavMeshAgent agent, Color colour)
        {
            if (!agent.isOnNavMesh || !agent.hasPath || agent.remainingDistance < 0.3f) return;
            Vector3[] corners = agent.path.corners;
            for (int i = 1; i < corners.Length; i++) ink.Dashes(corners[i - 1] + Vector3.up * 0.12f, corners[i] + Vector3.up * 0.12f, colour, 0.07f);
            ink.Dot(corners[^1] + Vector3.up * 0.15f, colour, 0.16f);
        }

        // ---------- hearing and radio ----------

        private void OnNoise(NoiseEvent noise)
        {
            var ring = new Ring { At = noise.Position, Radius = noise.Radius, Start = Time.time, Colour = Cyan };
            var path = new NavMeshPath();
            foreach (GuardBrain guard in guards)
                if (guard.isActiveAndEnabled && Who(guard) && guard.Hears(noise) && OnFloor(noise.Position, out Vector3 floor) &&
                    NavMesh.CalculatePath(floor, guard.transform.position, NavMesh.AllAreas, path)) ring.Ways.Add(path.corners);
            rings.Add(ring);
        }

        private void OnCall(GuardAlert call)
        {
            var ring = new Ring { At = call.SenderPosition, Radius = call.Radius, Start = Time.time, Colour = Magenta };
            foreach (GuardBrain guard in guards)
                if (guard.isActiveAndEnabled && Who(guard) && !ReferenceEquals(call.Sender, guard) && Vector3.Distance(guard.transform.position, call.SenderPosition) < call.Radius)
                    ring.Ways.Add(new[] { call.SenderPosition + Vector3.up * 1.6f, guard.transform.position + Vector3.up * 1.6f });
            rings.Add(ring);
        }

        private static bool OnFloor(Vector3 point, out Vector3 floor)
        {
            bool found = NavMesh.SamplePosition(point, out NavMeshHit hit, 2f, NavMesh.AllAreas);
            floor = hit.position;
            return found;
        }

        private void DrawRings()
        {
            rings.RemoveAll(r => Time.time - r.Start > RingSeconds);
            foreach (Ring ring in rings)
            {
                float t = (Time.time - ring.Start) / RingSeconds, grown = 1f - Mathf.Pow(1f - Mathf.Clamp01(t * 3f), 3f);
                Color colour = ring.Colour;
                colour.a = 1f - t;
                float y = 0.1f, small = ring.Radius < 5f ? 0.04f : 0.12f;
                ink.Circle(ring.At + Vector3.up * y, ring.Radius * grown, colour, small);
                if (ring.Radius > 5f)
                {
                    ink.Circle(ring.At + Vector3.up * y, ring.Radius * grown * 0.66f, colour, small * 0.6f);
                    ink.Circle(ring.At + Vector3.up * y, ring.Radius * grown * 0.33f, colour, small * 0.6f);
                }
                foreach (Vector3[] way in ring.Ways)
                    for (int i = 1; i < way.Length; i++) ink.Line(way[i - 1] + Vector3.up * 0.14f, way[i] + Vector3.up * 0.14f, colour, 0.06f);
            }
        }

        private NavMeshTriangulation? floors;

        private void DrawNavMesh()
        {
            floors ??= NavMesh.CalculateTriangulation();
            NavMeshTriangulation mesh = floors.Value;
            var fill = new Color(0.1f, 0.75f, 1f, 0.26f);
            var edge = new Color(0.4f, 0.9f, 1f, 0.55f);
            for (int i = 0; i < mesh.indices.Length; i += 3)
            {
                Vector3 up = Vector3.up * 0.05f, a = mesh.vertices[mesh.indices[i]] + up, b = mesh.vertices[mesh.indices[i + 1]] + up, c = mesh.vertices[mesh.indices[i + 2]] + up;
                ink.Quad(a, b, c, c, fill, fill);
                ink.Line(a, b, edge, 0.02f);
                ink.Line(b, c, edge, 0.02f);
            }
        }

        // ---------- labels ----------

        public static Color StateColour(string state) => state switch
        {
            "Chase" or "Attack" => Red,
            "Suspicious" or "Investigate" or "Search" or "Listen" or "Notice" or "Flee" or "Report" or "Cower" or "Shelter" => Yellow,
            "Stunned" or "Commanded" => Magenta,
            "Unconscious" => Blue,
            _ => Green,
        };

        private void Label(Component person, bool shown, string state, float suspicion, Vector3 camera)
        {
            if (!labels.TryGetValue(person, out TextMeshPro label))
            {
                if (!shown) return;
                label = new GameObject("ShowcaseLabel") { hideFlags = HideFlags.DontSave }.AddComponent<TextMeshPro>();
                label.fontSize = 3f;
                label.alignment = TextAlignmentOptions.Center;
                label.rectTransform.sizeDelta = new Vector2(8f, 1f);
                label.fontStyle = FontStyles.Bold;
                labels.Add(person, label);
            }
            shown &= Vector3.Distance(camera, person.transform.position) < 34f;
            label.gameObject.SetActive(shown);
            if (!shown) return;
            label.text = state.ToUpperInvariant() + (suspicion > 0.01f ? $"  {suspicion * 100f:0}%" : "");
            label.color = StateColour(state);
            Vector3 at = person.transform.position + Vector3.up * 2.75f;
            float distance = Vector3.Distance(camera, at);
            label.transform.SetPositionAndRotation(at, Quaternion.LookRotation(at - camera));
            label.transform.localScale = Vector3.one * Mathf.Clamp(distance / 8f, 0.6f, 3.2f);
        }
    }
}
