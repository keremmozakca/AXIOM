// MASK RECOGNITION — who a civilian takes the player for (REDESIGN_PLAN §8.1).
//   Before the mask: Lucian, a student everyone knows, so seeing him fills no suspicion (unmaskedProfile,
//   the Classmate profile). Noises are still heard.
//   After PlayerCostumeSwitch raises Masked: a stranger in a mask, so the civilian's own profile counts again.
// Only the SuspicionMeter's profile changes; the brain, its states and thresholds stay the same.
using Axiom.Player;
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public class MaskRecognition : MonoBehaviour
    {
        [SerializeField] private PlayerCostumeSwitch costume;
        [SerializeField] private SuspicionMeter meter;
        [Tooltip("Used while Lucian wears the academy uniform (no suspicion from seeing him).")]
        [SerializeField] private PerceptionProfile unmaskedProfile;
        [Tooltip("The civilian's own profile, used once AXIOM wears the mask.")]
        [SerializeField] private PerceptionProfile maskedProfile;

        private void OnEnable() => costume.Masked += OnMasked;

        private void OnDisable() => costume.Masked -= OnMasked;

        private void Start() => meter.SetProfile(costume.IsMasked ? maskedProfile : unmaskedProfile);

        private void OnMasked(bool instant) => meter.SetProfile(maskedProfile);
    }
}
