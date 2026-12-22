// GADGET ANIMATOR — the player's body while he uses a gadget: the overarm throw of the resonator and the short reach
// that puts a Volta trap down. It only listens (ResonatorThrower, VoltaPlacer) and sets Animator triggers on the "Gadget"
// layer (arms and chest; the legs keep walking). The resonator in his right hand is shown while he aims.
using UnityEngine;

namespace Axiom.Gadgets
{
    public class GadgetAnimator : MonoBehaviour
    {
        private static readonly int ThrowId = Animator.StringToHash("Throw");
        private static readonly int PlaceId = Animator.StringToHash("Place");

        [SerializeField] private Animator animator;
        [SerializeField] private ResonatorThrower thrower;
        [SerializeField] private VoltaPlacer placer;
        [Tooltip("The resonator model in his right hand.")]
        [SerializeField] private GameObject heldResonator;

        private void Awake() => heldResonator.SetActive(false);

        private void OnEnable()
        {
            thrower.HandChanged += OnHandChanged;
            thrower.ThrowStarted += OnThrow;
            placer.Placed += OnPlaced;
        }

        private void OnDisable()
        {
            thrower.HandChanged -= OnHandChanged;
            thrower.ThrowStarted -= OnThrow;
            placer.Placed -= OnPlaced;
        }

        private void OnHandChanged(bool holding) => heldResonator.SetActive(holding);

        private void OnThrow() => animator.SetTrigger(ThrowId);

        private void OnPlaced() => animator.SetTrigger(PlaceId);
    }
}
