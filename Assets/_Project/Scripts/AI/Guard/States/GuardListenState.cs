// LISTEN — "Did you hear that?". The guard heard a noise, but other guards are closer and go to look (GuardSquad): he
// stays where he is, turns towards the sound and watches that way for a few seconds.
// Leaves when: suspicion reaches 0.3 → Suspicious; a noise that is his to answer, or a radio call → Investigate;
// the time is up → back to Patrol or Post.
namespace Axiom.AI.Guard
{
    public class GuardListenState : GuardState
    {
        private float timer;

        public GuardListenState(GuardBrain brain) : base(brain) { }

        public override string Name => "Listen";
        public bool IsDone => timer >= Profile.listenSeconds;

        public override void Enter()
        {
            timer = 0f;
            Move.Stop();
        }

        public override void Tick(float deltaTime)
        {
            timer += deltaTime;
            Move.FaceTowards(brain.HeardPoint, deltaTime);
        }
    }
}
