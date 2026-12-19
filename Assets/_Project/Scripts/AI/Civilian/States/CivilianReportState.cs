// REPORT — runs to the nearest conscious guard. Next to him it reports on the radio channel ("intruder at the
// threat point"); the guard hears it like any radio call and goes to Investigate that point.
// Leaves when: reported → Calm; the guard is knocked out or already fighting, or it takes longer than
// reportTimeout → Flee.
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

        public CivilianReportState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Report";
        public bool IsDone { get; private set; }
        public bool Failed { get; private set; }

        public override void Enter()
        {
            guard = brain.NearestGuard();
            IsDone = false;
            Failed = guard == null;
            timer = 0f;
            nextRepath = 0f;
        }

        public override void Tick(float deltaTime)
        {
            if (IsDone || Failed) return;
            timer += deltaTime;
            if (guard.IsUnconscious || guard.IsInCombat || timer > Profile.reportTimeout)
            {
                Failed = true;
                return;
            }
            Vector3 guardPosition = guard.transform.position;
            if (Vector3.Distance(Transform.position, guardPosition) <= Profile.reportDistance)
            {
                Move.Stop();
                brain.ReportThreat();
                brain.Log($"reported to {guard.name}");
                IsDone = true;
                return;
            }
            if (timer < nextRepath) return;
            nextRepath = timer + RepathInterval;
            Move.MoveTo(guardPosition, Profile.runSpeed, Profile.reportDistance * 0.6f);
        }
    }
}
