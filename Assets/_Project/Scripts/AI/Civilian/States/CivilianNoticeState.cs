// NOTICE — "!": the civilian freezes for noticeTime seconds and stares at what frightened him. Somebody who sits gets up.
// Leaves when the freeze ends, by role (CivilianBrain.ChooseReaction): → Shelter, Cower, Report or Flee.
namespace Axiom.AI.Civilian
{
    public class CivilianNoticeState : CivilianState
    {
        private float timer;

        public CivilianNoticeState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Notice";
        public bool IsDone => timer >= Profile.noticeTime && brain.IsUp;

        public override void Enter()
        {
            timer = 0f;
            Move.Stop();
        }

        public override void Tick(float deltaTime)
        {
            timer += deltaTime;
            if (brain.IsUp) Move.FaceTowards(brain.ThreatPoint, deltaTime);
        }
    }
}
