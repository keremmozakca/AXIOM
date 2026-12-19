// "Look around" behaviour used by Patrol (at waypoints), Investigate and Search:
// the guard stands still and turns left and right around the direction it faced when it arrived.
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class LookAround
    {
        private const float SweepAngle = 70f;   // degrees to each side
        private const float SweepSpeed = 1.2f;  // radians per second of the sine wave

        private float baseYaw;
        private float timer;

        public float Elapsed => timer;

        public void Begin(Transform guard)
        {
            baseYaw = guard.eulerAngles.y;
            timer = 0f;
        }

        public void Tick(GuardMovement movement, float deltaTime)
        {
            timer += deltaTime;
            float yaw = baseYaw + Mathf.Sin(timer * SweepSpeed) * SweepAngle;
            movement.FaceRotation(Quaternion.Euler(0f, yaw, 0f), deltaTime);
        }
    }
}
