// CIVILIAN CROWD — the civilians know about each other (the civilians' GuardSquad, a plain static list).
//   People   : everybody in the level; CivilianPerception looks here for somebody who panics.
//   IsTaken  : somebody else hides at this spot already (SafePlaces prefers a free one).
using System.Collections.Generic;
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public static class CivilianCrowd
    {
        private const float Spacing = 1.2f; // metres between two people who hide

        private static readonly List<CivilianBrain> people = new List<CivilianBrain>();

        public static IReadOnlyList<CivilianBrain> People => people;

        public static void Join(CivilianBrain civilian) => people.Add(civilian);

        public static void Leave(CivilianBrain civilian) => people.Remove(civilian);

        public static bool IsTaken(CivilianBrain asking, Vector3 place)
        {
            foreach (CivilianBrain other in people)
                if (other != asking && other.HidingPlace.HasValue &&
                    (other.HidingPlace.Value - place).sqrMagnitude < Spacing * Spacing) return true;
            return false;
        }
    }
}
