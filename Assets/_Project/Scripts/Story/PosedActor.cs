// POSED ACTOR — somebody in the opening film: no AI and no NavMesh, only one animation and, if wanted, a walk in a straight
// line. Each shot has its own set of people under "Opening"; the Timeline switches the set on for that shot, and everybody in it
// starts from his mark (OnEnable).
using UnityEngine;

namespace Axiom.Story
{
    public class PosedActor : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [Tooltip("State in AC_Opening, named after its clip.")]
        [SerializeField] private string pose = "Idle_Loop";
        [Tooltip("Where in the clip he starts (0..1), so that two people never move together.")]
        [SerializeField, Range(0f, 1f)] private float startAt;
        [SerializeField, Min(0f)] private float animationSpeed = 1f;
        [Tooltip("Metres per second along his forward direction; 0 = he stays.")]
        [SerializeField] private float walkSpeed;

        [Tooltip("Optional: hangs straight down from the right hand; the controller's second layer holds that arm up.")]
        [SerializeField] private Transform lantern;

        private Vector3 mark;
        private bool hasMark;

        private void OnEnable()
        {
            if (!hasMark) mark = transform.position;
            hasMark = true;
            transform.position = mark;
            animator.speed = animationSpeed;
            animator.Play(pose, 0, startAt);
            animator.SetLayerWeight(1, lantern != null ? 1f : 0f);
        }

        private void Update()
        {
            if (walkSpeed != 0f) transform.position += transform.forward * (walkSpeed * Time.deltaTime);
        }

        private void LateUpdate()
        {
            if (lantern != null) lantern.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        }
    }
}
