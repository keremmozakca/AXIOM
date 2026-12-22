// LOOK AROUND — how a guard uses his eyes while he stands: at a post, at a patrol stop, and while he investigates or
// searches. He looks one way for a moment, turns, looks the next way: straight, left, straight, right, and again.
//   Straight = the direction he is given (a door, a window, a person: PatrolRoute's "Look At"), or the way he came.
//   The side glances only go where there is something to see: a direction that ends at a wall closer than OpenDistance is
//   turned aside, step by step, until the view is open (VisionSensor.FreeDistance). So nobody studies a wall.
// straightSeconds and glanceSeconds set the mood: long and calm at a post, short and nervous in a search.
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class LookAround
    {
        private const float GlanceAngle = 60f;   // degrees to each side
        private const float OpenDistance = 3f;   // a glance needs this much free view (m)
        private const float WallDistance = 1.6f; // straight ahead may be closer (a door), but not closer than this
        private const float Step = 20f;

        private readonly float[] yaws = new float[4];
        private float straightSeconds, glanceSeconds;
        private float timer;

        public float Elapsed => timer;

        // One round of looks takes this long (GuardPostState begins a new one then).
        public float RoundSeconds => 2f * (straightSeconds + glanceSeconds);

        public void Begin(VisionSensor vision, float straightYaw, float straight, float glance)
        {
            straightSeconds = straight;
            glanceSeconds = glance;
            timer = 0f;
            float ahead = OpenYaw(vision, straightYaw, WallDistance);
            yaws[0] = yaws[2] = ahead;
            yaws[1] = OpenYaw(vision, ahead - GlanceAngle, OpenDistance);
            yaws[3] = OpenYaw(vision, ahead + GlanceAngle, OpenDistance);
        }

        public void Tick(NpcMovement movement, float deltaTime)
        {
            timer += deltaTime;
            float half = straightSeconds + glanceSeconds;
            int turn = (int)(timer / half) % 2 * 2;                    // 0 = straight + left, 2 = straight + right
            if (timer % half >= straightSeconds) turn++;
            movement.FaceRotation(Quaternion.Euler(0f, yaws[turn], 0f), deltaTime);
        }

        // The wanted direction, or the nearest one with enough free view; the most open one if there is none.
        private static float OpenYaw(VisionSensor vision, float wanted, float needed)
        {
            float best = wanted, bestDistance = 0f;
            for (float offset = 0f; offset <= 180f; offset += Step)
            for (int side = -1; side <= 1; side += 2)
            {
                float yaw = wanted + offset * side;
                float free = vision.FreeDistance(yaw);
                if (free >= needed) return yaw;
                if (free <= bestDistance) continue;
                bestDistance = free;
                best = yaw;
            }
            return best;
        }
    }
}
