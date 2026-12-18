// One state of an NPC state machine. The brain calls Enter once when the state starts, Tick every frame
// while it is active and Exit once when it ends. States only describe behaviour; the brain decides
// when to switch (all transitions are in one method, so they are easy to find and explain).
namespace Axiom.AI
{
    public interface IState
    {
        string Name { get; }
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }
}
