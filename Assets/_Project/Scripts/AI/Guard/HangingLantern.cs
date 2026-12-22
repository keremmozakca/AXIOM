// The gas lantern of a guard (R5): it hangs straight down however he moves, and its light goes out while he lies
// unconscious or stunned. In a fight he needs the hand for a weapon, so he hooks it to his belt (I4) and takes it up again
// when the fight is over; the Animator's "Lantern" bool lifts the arm only while it is in his hand.
// When it comes near the floor (he falls), it tips over and lies on its side. The light warns the player where he is, and it
// really lights the way: the LightZone in front of the guard makes a player who stands in it easier to see. It goes out
// together with the flame.
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class HangingLantern : MonoBehaviour
    {
        private static readonly int LanternId = Animator.StringToHash("Lantern");

        [SerializeField] private GuardBrain brain;
        [SerializeField] private Animator animator;
        [SerializeField] private Light flame;
        [Tooltip("The pool of light in front of the guard.")]
        [SerializeField] private GameObject lightPool;
        [Tooltip("The hook on his belt, where it hangs during a fight.")]
        [SerializeField] private Transform beltHook;
        [Tooltip("Height above the floor (metres) under which the lantern starts to tip over: about its own length.")]
        [SerializeField, Min(0.05f)] private float tipHeight = 0.4f;

        private Transform hand;
        private Vector3 placeInHand;

        private void Awake()
        {
            hand = transform.parent;
            placeInHand = transform.localPosition;
        }

        private void OnEnable() => brain.StateChanged += OnStateChanged;

        private void OnDisable() => brain.StateChanged -= OnStateChanged;

        private void OnStateChanged(string state)
        {
            bool standing = !brain.IsUnconscious && !brain.IsStunned;
            flame.enabled = standing;
            lightPool.SetActive(standing);
            if (standing) Hang(brain.IsInCombat ? beltHook : hand); // when he falls it stays where it is
            animator.SetBool(LanternId, standing && !brain.IsInCombat);
        }

        private void Hang(Transform holder)
        {
            if (transform.parent == holder) return;
            transform.SetParent(holder, true); // keeps its size
            transform.localPosition = holder == hand ? placeInHand : Vector3.zero;
        }

        private void LateUpdate()
        {
            float height = transform.position.y - brain.transform.position.y;
            float tip = Mathf.Clamp01(1f - height / tipHeight) * 90f;
            transform.rotation = Quaternion.Euler(0f, brain.transform.eulerAngles.y, tip);
        }
    }
}
