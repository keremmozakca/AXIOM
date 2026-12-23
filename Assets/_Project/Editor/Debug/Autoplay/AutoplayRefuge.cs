// AUTOPLAY REFUGE — where the Autoplay pilot hides while a guard hunts it (Editor only). Until I7 it ran to the last
// checkpoint and stood there in the open, which no person would do; the deaths this caused said nothing about the balance.
// Now it looks for a floor point round it that no fighting guard can see: metres to walk + 40 when it is in sight + 15 when it is
// closer than 6 m to a guard. It chooses again when a guard sees the chosen point, at most twice a second.
using Axiom.AI;
using Axiom.AI.Guard;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.EditorTools.Autoplay
{
    public sealed class AutoplayRefuge
    {
        private static readonly float[] Rings = { 4f, 8f, 12f, 17f, 23f };

        private readonly NavMeshPath path = new NavMeshPath();
        private Vector3 chosen;
        private float nextChoice, chosenUntil;

        public Vector3 Find(Vector3 from, GuardBrain[] guards)
        {
            if (Time.time < nextChoice || Time.time < chosenUntil && !Seen(chosen, guards)) return chosen;
            nextChoice = Time.time + 0.5f;
            chosenUntil = Time.time + 6f;
            float best = Cost(from, 0f, guards);
            chosen = from;
            foreach (float ring in Rings)
            {
                for (int i = 0; i < 16; i++)
                {
                    Vector3 point = from + Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward * ring;
                    if (!NavMesh.SamplePosition(point, out NavMeshHit hit, 1.5f, NavMesh.AllAreas)) continue;
                    if (!NavPaths.TryWalkingDistance(from, hit.position, path, out float walk)) continue;
                    float cost = Cost(hit.position, walk, guards);
                    if (cost >= best) continue;
                    best = cost;
                    chosen = hit.position;
                }
            }
            return chosen;
        }

        private static float Cost(Vector3 point, float walk, GuardBrain[] guards)
        {
            float cost = walk + (Seen(point, guards) ? 40f : 0f);
            foreach (GuardBrain guard in guards)
                if (guard.IsInCombat && Vector3.Distance(guard.transform.position, point) < 6f) cost += 15f;
            return cost;
        }

        // Feet, chest and head, like the guards' own VisionSensor: behind a railing the head still shows.
        private static bool Seen(Vector3 point, GuardBrain[] guards)
        {
            int walls = LayerMask.GetMask("Environment", "VisionBlocker");
            foreach (GuardBrain guard in guards)
            {
                if (!guard.IsInCombat) continue;
                foreach (float height in new[] { 0.2f, 0.9f, 1.6f })
                    if (!Physics.Linecast(guard.transform.position + Vector3.up * 1.7f, point + Vector3.up * height, walls)) return true;
            }
            return false;
        }
    }
}
