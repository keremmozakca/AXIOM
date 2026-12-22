// AUTOPLAY WALKER — turns a destination into steering for the Autoplay test (Editor only): the NavMesh gives the corners,
// the virtual pad pushes the stick towards the next one, and the real CharacterController does the walking.
// It also notices when the player should be moving but is not (a prop or a door in the way): it logs the spot, then
// tries to get free by jumping and side-stepping, as a person would. BlockedSeconds tells the pilot to give up.
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.LowLevel;

namespace Axiom.EditorTools.Autoplay
{
    public sealed class AutoplayWalker
    {
        private const float RepathInterval = 0.4f;
        private const float CornerReached = 0.45f;

        private readonly AutoplayPad pad;
        private readonly NavMeshPath path = new NavMeshPath();
        private Vector3[] corners = new Vector3[0];
        private int corner;
        private float nextRepath;
        private Vector3 anchor;       // where the player was when he last made progress
        private float anchorTime;
        private bool reported;
        private float sideStepUntil;
        private float sideStepSign = 1f;

        public AutoplayWalker(AutoplayPad pad) => this.pad = pad;

        public bool PathComplete { get; private set; }
        public float BlockedSeconds => Time.time - anchorTime;

        public void ResetProgress(Vector3 position)
        {
            anchor = position;
            anchorTime = Time.time;
            reported = false;
            nextRepath = 0f;
        }

        // Returns the flat distance that is left to the destination.
        public float WalkTo(Vector3 position, Vector3 destination, bool sprint, Transform camera)
        {
            if (Time.time >= nextRepath) Repath(position, destination);
            while (corner < corners.Length - 1 && Flat(corners[corner] - position).magnitude < CornerReached) corner++;

            Vector3 next = corner < corners.Length ? corners[corner] : destination;
            Vector3 direction = Flat(next - position);
            // At the end of the path: face the object itself (the NavMesh ends in front of a desk or a console).
            if (corner >= corners.Length - 1 && direction.magnitude < CornerReached) direction = Flat(destination - position);
            WatchProgress(position);
            if (Time.time < sideStepUntil) direction = Quaternion.Euler(0f, 70f * sideStepSign, 0f) * direction;
            pad.Steer(direction, sprint, camera);
            return Flat(destination - position).magnitude;
        }

        private void Repath(Vector3 position, Vector3 destination)
        {
            nextRepath = Time.time + RepathInterval;
            if (!NavMesh.SamplePosition(position, out NavMeshHit from, 2f, NavMesh.AllAreas)) return;
            if (!TryFloorUnder(destination, out NavMeshHit to)) return;
            if (!NavMesh.CalculatePath(from.position, to.position, NavMesh.AllAreas, path)) return;
            PathComplete = path.status == NavMeshPathStatus.PathComplete;
            corners = path.corners;
            corner = Mathf.Min(1, corners.Length - 1);
        }

        // SamplePosition looks straight up and down first, so with a large radius the radio on the clock gallery was
        // "found" on the roof above it. A small radius keeps to the floor the object stands on.
        public static bool TryFloorUnder(Vector3 point, out NavMeshHit hit) =>
            NavMesh.SamplePosition(point, out hit, 1.6f, NavMesh.AllAreas) || NavMesh.SamplePosition(point, out hit, 3f, NavMesh.AllAreas);

        private void WatchProgress(Vector3 position)
        {
            if ((position - anchor).magnitude > 0.6f)
            {
                ResetProgress(position);
                return;
            }
            if (BlockedSeconds < 2f || Time.time < sideStepUntil + 0.6f) return;
            if (!reported)
            {
                reported = true;
                Vector3 ahead = corner < corners.Length ? corners[corner] : position;
                Debug.Log($"[AUTOPLAY] STUCK at {position:F1} on the way to {ahead:F1} (blocked by {WhatIsAhead(position, ahead)})");
            }
            sideStepSign = -sideStepSign;
            sideStepUntil = Time.time + 0.7f;
            pad.Tap(GamepadButton.South);
        }

        private static string WhatIsAhead(Vector3 position, Vector3 ahead)
        {
            Vector3 direction = Flat(ahead - position).normalized;
            Vector3 bottom = position + Vector3.up * 0.45f, top = position + Vector3.up * 1.4f;
            return Physics.CapsuleCast(bottom, top, 0.25f, direction, out RaycastHit hit, 1f,
                ~LayerMask.GetMask("Player", "Ignore Raycast"), QueryTriggerInteraction.Ignore)
                ? $"{hit.collider.transform.parent?.name}/{hit.collider.name}" : "nothing";
        }

        private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
