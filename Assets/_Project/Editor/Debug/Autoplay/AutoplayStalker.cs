// AUTOPLAY STALKER — how the Autoplay pilot gets behind a guard for a takedown (Editor only).
// It walks to the spot behind his back, but waits while that would mean crossing his view (nearer than 7 m and in front of
// him). A guard who is asleep or stunned can be walked round at once. While a guard fights, the pilot hides
// instead (AutoplayRefuge). After 12 s of waiting it goes anyway, as an impatient person would, and says so in the log.
using Axiom.AI.Guard;
using UnityEngine;

namespace Axiom.EditorTools.Autoplay
{
    public sealed class AutoplayStalker
    {
        private const float Patience = 12f;

        private readonly AutoplayLog log;
        private readonly AutoplayRefuge refuge = new AutoplayRefuge();
        private float waitingSince;
        private bool reported;

        public AutoplayStalker(AutoplayLog log) => this.log = log;

        // False = keep still for now.
        public bool TryGetPoint(Vector3 position, GuardBrain brain, bool chased, GuardBrain[] guards, out Vector3 point)
        {
            Transform guard = brain.transform;
            point = guard.position - guard.forward * 0.9f;
            if (chased)
            {
                point = refuge.Find(position, guards);
                return (point - position).magnitude > 0.8f;
            }

            Vector3 toPlayer = position - guard.position;
            bool helpless = brain.IsStunned || brain.IsCommanded; // knocked down by a Volta trap, or asleep
            if (helpless || toPlayer.magnitude > 7f || Vector3.Angle(guard.forward, toPlayer) > 95f)
            {
                waitingSince = Time.time;
                reported = false;
                return true;
            }
            if (Time.time - waitingSince < Patience) return false;
            if (!reported) log.Write($"waited {Patience:0} s for {brain.name} to turn ({brain.CurrentStateName}, {toPlayer.magnitude:0.0} m): going anyway");
            reported = true;
            return true;
        }
    }
}
