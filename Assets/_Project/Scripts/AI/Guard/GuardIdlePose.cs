// IDLE POSE — a guard at his post folds his arms for a while, lets them hang, folds them again. It only sets the
// Animator's "Pose" number (0 = plain idle, 1 = arms folded); the controller plays the pose while he stands still.
// It listens to GuardBrain.StateChanged: as soon as he leaves Post (suspicious, chasing, knocked out) the arms come down.
// Update runs only while he is at his post (the component switches itself off otherwise).
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardIdlePose : MonoBehaviour
    {
        [SerializeField] private GuardBrain brain;
        [SerializeField] private Animator animator;
        [Tooltip("Shortest and longest time (s) with the arms hanging, before he folds them.")]
        [SerializeField] private Vector2 plainSeconds = new Vector2(4f, 9f);
        [Tooltip("Shortest and longest time (s) with the arms folded.")]
        [SerializeField] private Vector2 foldedSeconds = new Vector2(10f, 20f);

        private static readonly int PoseId = Animator.StringToHash("Pose");

        private bool folded;
        private float changeAt;

        private void Awake()
        {
            brain.StateChanged += OnStateChanged;
            enabled = false;
        }

        private void OnDestroy() => brain.StateChanged -= OnStateChanged;

        private void OnStateChanged(string state)
        {
            enabled = state == "Post";
            SetFolded(false);
        }

        private void Update()
        {
            if (Time.time >= changeAt) SetFolded(!folded);
        }

        private void SetFolded(bool value)
        {
            folded = value;
            Vector2 range = folded ? foldedSeconds : plainSeconds;
            changeAt = Time.time + Random.Range(range.x, range.y);
            animator.SetInteger(PoseId, folded ? 1 : 0);
        }
    }
}
