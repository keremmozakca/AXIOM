// CIVILIAN PERCEPTION — what a civilian knows about the danger, updated once per frame by CivilianBrain (step 1, Sense).
// A plain C# class, like GuardPerception. How easily he is frightened depends on what he is doing (Attention):
//   Relaxed : everything counts. He recognises AXIOM (suspicion full), or a few times a second he looks for trouble: a
//             knocked-out guard, a guard who is fighting, somebody else who panics within panicRadius.
//   Hiding  : he is in a safe place already. Only AXIOM himself, seen closer than disturbDistance, chases him out again.
//             (Any glimpse used to be enough: the endless flee - calm - notice loop.)
//   Scared  : he is reacting already; only the place of the threat is kept up to date.
// HasNewThreat is read by CivilianBrain.ChooseNextState and cleared every frame.
using System.Collections.Generic;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Player;
using Axiom.World;
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public class CivilianPerception
    {
        public enum Attention { Relaxed, Hiding, Scared }

        private const float LookInterval = 0.25f; // bodies and frightened people do not need a look every frame
        private const float ChestHeight = 1.2f;

        private readonly CivilianBrain brain;
        private readonly CivilianProfile profile;
        private readonly VisionSensor vision;
        private readonly SuspicionMeter suspicion;
        private readonly StealthTarget target;
        private readonly HashSet<GuardTakedownTarget> seenBodies = new HashSet<GuardTakedownTarget>();
        private float nextLook;
        private float blindUntil; // under the Mesmer order "Forget": does not notice AXIOM until then

        public Vector3 ThreatPoint { get; private set; }      // where the danger is (AXIOM, a gunshot, a body)
        public bool ThreatIsPlayer { get; private set; }      // he has seen AXIOM himself
        public bool IsSecondHand { get; private set; }        // only frightened by somebody else's panic
        public bool HasNewThreat { get; private set; }
        public float TimeSinceSeen { get; private set; } = float.PositiveInfinity; // AXIOM out of sight for so long

        public CivilianPerception(CivilianBrain brain, VisionSensor vision, SuspicionMeter suspicion, StealthTarget target)
        {
            this.brain = brain;
            this.vision = vision;
            this.suspicion = suspicion;
            this.target = target;
            profile = brain.Profile;
        }

        private bool IsBlind => Time.time < blindUntil;

        public void Sense(Attention attention, float deltaTime)
        {
            vision.Sense();
            bool sees = !IsBlind && vision.CanSeeTarget;
            suspicion.Tick(sees ? vision.Visibility : 0f, deltaTime);
            TimeSinceSeen = sees ? 0f : TimeSinceSeen + deltaTime;
            bool recognised = sees && suspicion.Value >= profile.chaseThreshold;

            switch (attention)
            {
                case Attention.Relaxed:
                    if (recognised) Frighten(target.Position, true);
                    else if (!IsBlind && Time.time >= nextLook) LookForTrouble();
                    break;
                case Attention.Hiding:
                    // Suspicion stays at 0 for a student in uniform, so Lucian without the mask disturbs nobody.
                    if (sees && suspicion.Value >= profile.suspiciousThreshold && vision.DistanceToTarget < profile.disturbDistance)
                        Frighten(target.Position, true);
                    break;
                case Attention.Scared:
                    if (recognised || sees && ThreatIsPlayer) SetThreat(target.Position, true, false);
                    break;
            }
        }

        // A shot or a blow. Someone who hides already stays where he is (CivilianCalmState starts to count again).
        public void Hear(NoiseEvent noise)
        {
            if (noise.Type == NoiseType.Gunshot || noise.Type == NoiseType.Takedown) Frighten(noise.Position, false);
        }

        public void Frighten(Vector3 point, bool isPlayer, bool secondHand = false)
        {
            if (IsBlind) return;
            SetThreat(point, isPlayer, secondHand);
            HasNewThreat = true;
        }

        public void ClearNewThreat() => HasNewThreat = false;

        // The Mesmer order "Forget".
        public void Forget(float seconds)
        {
            blindUntil = Time.time + seconds;
            suspicion.Clear();
            ThreatIsPlayer = false;
            HasNewThreat = false;
        }

        private void SetThreat(Vector3 point, bool isPlayer, bool secondHand)
        {
            ThreatPoint = point;
            ThreatIsPlayer = isPlayer;
            IsSecondHand = secondHand;
        }

        // ---------- Trouble that is not AXIOM himself ----------

        private void LookForTrouble()
        {
            nextLook = Time.time + LookInterval;
            foreach (GuardTakedownTarget body in GuardTakedownTarget.UnreportedBodies)
            {
                if (seenBodies.Contains(body) || !CanSee(body.Position + Vector3.up * 0.3f)) continue;
                seenBodies.Add(body);
                Frighten(body.Position, false);
                return;
            }
            foreach (GuardBrain guard in GuardSquad.Guards)
            {
                if (!guard.IsInCombat || !CanSee(guard.transform.position + Vector3.up * ChestHeight)) continue;
                Frighten(guard.LastKnownPlayerPosition, false);
                return;
            }
            foreach (CivilianBrain other in CivilianCrowd.People)
            {
                if (other == brain || !other.IsPanicking) continue;
                Vector3 chest = other.transform.position + Vector3.up * ChestHeight;
                float distance = Vector3.Distance(chest, brain.transform.position);
                if (distance > profile.panicRadius || !CanSee(chest)) continue;
                Frighten(other.ThreatPoint, false, true);
                return;
            }
        }

        private bool CanSee(Vector3 point) => vision.CanSeePoint(point, LightZone.IsLit(point));
    }
}
