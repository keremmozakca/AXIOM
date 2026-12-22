// How an NPC stands while it has nothing to do: talking with the hands or sitting on a chair (the professors, R5).
// It only sets the Animator's "Pose" number once; the controller plays the pose while the NPC stands still and leaves
// it by itself when the NPC walks away or cowers.
using UnityEngine;

namespace Axiom.AI
{
    public class NpcPose : MonoBehaviour
    {
        public enum Pose { Stand = 0, Talk = 1, Sit = 2 }

        [SerializeField] private Animator animator;
        [SerializeField] private Pose pose = Pose.Stand;

        private static readonly int PoseId = Animator.StringToHash("Pose");

        private void OnEnable() => animator.SetInteger(PoseId, (int)pose);
    }
}
