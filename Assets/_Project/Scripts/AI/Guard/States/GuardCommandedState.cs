// COMMANDED — under a Mesmer order (GDD "Emir altında"). The guard senses nothing (the brain skips Sense) and
// carries out the one order he was given:
//   SearchThere    : walks to the point and looks around it.
//   OpenDoor       : walks to the door, works the lock for a moment, then the door order runs (AtPoint).
//   ForgetAndSleep : forgets the player and falls asleep on the spot for the given seconds.
// Then he forgets the order itself (suspicion cleared) and the brain sends him back to his routine (Patrol or Post).
// A safety timeout ends a walk that never arrives (a point off the NavMesh).
using System;
using Axiom.Core;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardCommandedState : GuardState
    {
        private const float WorkTime = 1.5f;   // seconds spent at the door
        private const float Timeout = 90f;    // the archivist walks down from the gallery: ~40 m at walk speed

        private readonly LookAround lookAround = new LookAround();
        private float timer;
        private bool arrived;

        public GuardCommandedState(GuardBrain brain) : base(brain) { }

        public override string Name => "Commanded";
        public MesmerOrder Order { get; set; }
        public Vector3 Point { get; set; }
        public float SleepSeconds { get; set; } = 20f;
        public Action AtPoint { get; set; }      // what to do on arrival (OpenDoor: unlock the archive)
        public bool IsDone { get; private set; }

        public override void Enter()
        {
            timer = 0f;
            arrived = false;
            IsDone = false;
            brain.Suspicion.Clear();
            brain.Bark(Order == MesmerOrder.ForgetAndSleep ? "...so tired..." : "Yes... at once.");
            if (Order == MesmerOrder.ForgetAndSleep) Move.Stop();
            else Move.MoveTo(Point, Profile.walkSpeed, 0.6f);
        }

        public override void Tick(float deltaTime)
        {
            timer += deltaTime;
            if (Order == MesmerOrder.ForgetAndSleep)
            {
                IsDone = timer >= SleepSeconds;
                return;
            }

            if (!arrived)
            {
                if (timer >= Timeout) IsDone = true;
                if (!Move.HasArrived()) return;
                arrived = true;
                timer = 0f;
                Move.Stop();
                lookAround.Begin(brain.Vision, Transform.eulerAngles.y, 0.8f, 0.9f);
                return;
            }

            if (Order == MesmerOrder.SearchThere)
            {
                lookAround.Tick(Move, deltaTime);
                IsDone = lookAround.Elapsed >= Profile.investigateLookTime;
            }
            else if (timer >= WorkTime) // OpenDoor
            {
                AtPoint?.Invoke();
                IsDone = true;
            }
        }

        public override void Exit()
        {
            AtPoint = null;
            brain.Suspicion.Clear(); // he forgets the moment he was commanded
        }
    }
}
