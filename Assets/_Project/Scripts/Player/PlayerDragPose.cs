// The player's hands while he drags a body: Humanoid IK puts them under the guard's arms (the walk itself is the "Drag" state
// of the Animator, a crouched walk played backwards). Sits on the character model, because Unity calls OnAnimatorIK only there.
// The IK pass is switched on for the first layer of AC_Player (DragStateBuilder).
using Axiom.Core;
using UnityEngine;

namespace Axiom.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerDragPose : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private PlayerBodyDrag drag;
        [Tooltip("How far he bends down to the body (0 = not at all, 1 = as far as he can).")]
        [SerializeField, Range(0f, 1f)] private float bend = 0.45f;

        private static readonly int DraggingId = Animator.StringToHash("Dragging");

        private void Update() => animator.SetBool(DraggingId, drag.IsDragging);

        private void OnAnimatorIK(int layer)
        {
            if (layer != 0 || !drag.IsDragging) return;
            IDraggable body = drag.Body;
            // His arms are on the same sides as the player's when he lies on his back, on the other sides on his face.
            bool sameSide = Vector3.Dot(body.RightArm.position - body.LeftArm.position, drag.transform.right) > 0f;
            Reach(AvatarIKGoal.LeftHand, sameSide ? body.LeftArm : body.RightArm);
            Reach(AvatarIKGoal.RightHand, sameSide ? body.RightArm : body.LeftArm);
            animator.SetLookAtWeight(drag.Hold, bend, 0.6f);
            animator.SetLookAtPosition((body.LeftArm.position + body.RightArm.position) * 0.5f);
        }

        private void Reach(AvatarIKGoal hand, Transform arm)
        {
            animator.SetIKPositionWeight(hand, drag.Hold);
            animator.SetIKPosition(hand, arm.position);
        }
    }
}
