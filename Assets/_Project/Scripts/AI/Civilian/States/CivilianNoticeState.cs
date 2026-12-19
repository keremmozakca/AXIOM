// NOTICE — "!": the civilian freezes for noticeTime seconds and stares at what scared it.
// Leaves when the freeze ends: AXIOM close → Cower; a guard in reach → Report; otherwise → Flee.
namespace Axiom.AI.Civilian
{
    public class CivilianNoticeState : CivilianState
    {
        private float timer;

        public CivilianNoticeState(CivilianBrain brain) : base(brain) { }

        public override string Name => "Notice";
        public bool IsDone => timer >= Profile.noticeTime;

        public override void Enter()
        {
            timer = 0f;
            Move.Stop();
        }

        public override void Tick(float deltaTime)
        {
            timer += deltaTime;
            Move.FaceTowards(brain.ThreatPoint, deltaTime);
        }
    }
}
