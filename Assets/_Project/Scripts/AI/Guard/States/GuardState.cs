// Base class for the guard states: stores the brain (which owns the agent, sensors and profile)
// so each state only has to write Enter, Tick and Exit. Move = the guard's GuardMovement (walk, stop, turn).
using UnityEngine;

namespace Axiom.AI.Guard
{
    public abstract class GuardState : IState
    {
        protected readonly GuardBrain brain;

        protected GuardState(GuardBrain brain) => this.brain = brain;

        public abstract string Name { get; }
        protected GuardProfile Profile => brain.Profile;
        protected Transform Transform => brain.transform;
        protected GuardMovement Move => brain.Movement;

        public virtual void Enter() { }
        public abstract void Tick(float deltaTime);
        public virtual void Exit() { }
    }
}
