// Base class for the civilian states: stores the brain (which owns the agent, sensors and profile), so each
// state only has to write Enter, Tick and Exit. Move = the civilian's NpcMovement (walk, run, stop, turn).
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public abstract class CivilianState : IState
    {
        protected readonly CivilianBrain brain;

        protected CivilianState(CivilianBrain brain) => this.brain = brain;

        public abstract string Name { get; }
        protected CivilianProfile Profile => brain.Profile;
        protected Transform Transform => brain.transform;
        protected NpcMovement Move => brain.Movement;

        public virtual void Enter() { }
        public abstract void Tick(float deltaTime);
        public virtual void Exit() { }
    }
}
