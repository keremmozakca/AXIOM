// How an NPC stands while it has nothing to do: talking with the hands or sitting on a chair (the professors, R5).
// It sets the Animator's "Pose" number: Take at his place, Release when he has to leave it. Somebody who sits needs a moment
// to get up (Sitting_Exit), so the states wait for IsUp before they walk off.
using UnityEngine;

namespace Axiom.AI
{
    public class NpcPose : MonoBehaviour
    {
        public enum Pose { Stand = 0, Talk = 1, Sit = 2 }

        [SerializeField] private Animator animator;
        [SerializeField] private Pose pose = Pose.Stand;
        [Tooltip("How long it takes to get up from the chair (s).")]
        [SerializeField, Min(0f)] private float standUpSeconds = 0.9f;

        private static readonly int PoseId = Animator.StringToHash("Pose");

        private bool taken;
        private float upAt;

        public bool Sits => pose == Pose.Sit;
        public bool IsUp => !taken && Time.time >= upAt;

        private void OnEnable() => Take(); // everybody starts at his place

        public void Take()
        {
            taken = true;
            animator.SetInteger(PoseId, (int)pose);
        }

        public void Release()
        {
            if (!taken) return;
            taken = false;
            upAt = Sits ? Time.time + standUpSeconds : Time.time;
            animator.SetInteger(PoseId, (int)Pose.Stand);
        }
    }
}
