// REPORT — runs to the nearest conscious guard and shows him where the danger is:
//   1. next to him the guard stops and turns to the civilian (GuardBrain.ListenTo),
//   2. the civilian turns to the danger and points at it,
//   3. halfway through he reports on the radio channel ("intruder at the threat point"): the guard hears it like any radio
//      call, answers "I'd better check that." and goes to Investigate the point.
// Leaves when: he has pointed for pointTime → Calm; the guard is out of action or already fighting, or it takes longer
// than reportTimeout → Flee.
using Axiom.AI.Guard;
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public class CivilianReportState : CivilianState
    {
        private const float RepathInterval = 0.5f; // the guard moves, so the path is refreshed twice a second

        private GuardBrain guard;
        private float timer;
        private float nextRepath;
        private float pointing; // seconds since he started to point
        private bool reported;

        public CivilianReportState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Report";
        public bool IsDone { get; private set; }
        public bool Failed { get; private set; }

        public override void Enter()
        {
            guard = brain.NearestGuard(Profile.reportGuardRange, false);
            pointing = -1f;
            reported = false;
            IsDone = false;
            Failed = guard == null;
            timer = 0f;
            nextRepath = 0f;
        }

        public override void Tick(float deltaTime)
        {
            if (IsDone || Failed) return;
            timer += deltaTime;
            if (pointing >= 0f)
            {
                Point(deltaTime);
                return;
            }
            if (guard.IsUnconscious || guard.IsStunned || guard.IsAsleep || guard.IsInCombat || timer > Profile.reportTimeout)
            {
                Failed = true;
                return;
            }
            Vector3 guardPosition = guard.transform.position;
            if (Vector3.Distance(Transform.position, guardPosition) <= Profile.reportDistance)
            {
                Move.Stop();
                guard.ListenTo(Transform.position);
                brain.SetPointing(true);
                pointing = 0f;
                return;
            }
            if (timer < nextRepath) return;
            nextRepath = timer + RepathInterval;
            Move.MoveTo(guardPosition, Profile.runSpeed, Profile.reportDistance * 0.6f);
        }

        public override void Exit() => brain.SetPointing(false);

        private void Point(float deltaTime)
        {
            pointing += deltaTime;
            Move.FaceTowards(brain.ThreatPoint, deltaTime);
            if (!reported && pointing >= Profile.pointTime * 0.5f)
            {
                reported = true;
                brain.ReportThreat();
                brain.Log($"reported to {guard.name}");
            }
            IsDone = pointing >= Profile.pointTime;
        }
    }
}
