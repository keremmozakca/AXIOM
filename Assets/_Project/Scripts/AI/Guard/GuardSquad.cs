// GUARD SQUAD — the little the guards know about each other, so that they do not all do the same thing.
//   ShouldAnswer : a noise is answered by the nearest guards who heard it (GuardProfile.noiseResponders, two); the others
//                  stay at their work and only look that way (GuardListenState).
//   IsWithinWalk : a radio call is only for guards who can be there soon; the walk counts, not the straight line.
//   IsTaken      : another guard is already walking to that search point, so take a different one.
// A plain static class: every GuardBrain joins in OnEnable and leaves in OnDisable, so nothing has to be wired by hand.
// It works on events only (a noise, a radio call, a new search point), never per frame.
using System.Collections.Generic;
using Axiom.Core.Events;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Guard
{
    public static class GuardSquad
    {
        private const float SearchSpacing = 3f; // two searchers keep their points at least this far apart (m)

        private static readonly List<GuardBrain> guards = new List<GuardBrain>();
        private static NavMeshPath path; // reused; made on first use (Unity does not allow it in a static initialiser)

        public static IReadOnlyList<GuardBrain> Guards => guards;

        public static void Join(GuardBrain guard) => guards.Add(guard);

        public static void Leave(GuardBrain guard) => guards.Remove(guard);

        public static bool ShouldAnswer(GuardBrain guard, NoiseEvent noise)
        {
            float own = (guard.transform.position - noise.Position).sqrMagnitude;
            int closer = 0;
            foreach (GuardBrain other in guards)
            {
                if (other == guard || !other.CanAnswer) continue;
                if ((other.transform.position - noise.Position).sqrMagnitude >= own) continue;
                if (other.Hears(noise) && ++closer >= guard.Profile.noiseResponders) return false;
            }
            return true;
        }

        public static bool IsWithinWalk(GuardBrain guard, Vector3 point, float longestWalk)
        {
            path ??= new NavMeshPath();
            if (!NavMesh.SamplePosition(point, out NavMeshHit hit, 2f, NavMesh.AllAreas)) return false;
            return NavPaths.TryWalkingDistance(guard.transform.position, hit.position, path, out float walk) && walk <= longestWalk;
        }

        public static bool IsTaken(GuardBrain guard, Vector3 point)
        {
            foreach (GuardBrain other in guards)
                if (other != guard && other.IsSearching &&
                    (other.Agent.destination - point).sqrMagnitude < SearchSpacing * SearchSpacing) return true;
            return false;
        }
    }
}
