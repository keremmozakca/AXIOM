// The gas lantern in a guard's hand (R5): it hangs straight down however the arm swings, and its light goes out while the
// guard lies unconscious or stunned. The light warns the player where he is; it does not change what he can see.
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class HangingLantern : MonoBehaviour
    {
        [SerializeField] private GuardBrain brain;
        [SerializeField] private Light flame;

        private void OnEnable() => brain.StateChanged += OnStateChanged;

        private void OnDisable() => brain.StateChanged -= OnStateChanged;

        private void OnStateChanged(string state) => flame.enabled = !brain.IsUnconscious && !brain.IsStunned;

        private void LateUpdate() => transform.rotation = Quaternion.Euler(0f, brain.transform.eulerAngles.y, 0f);
    }
}
