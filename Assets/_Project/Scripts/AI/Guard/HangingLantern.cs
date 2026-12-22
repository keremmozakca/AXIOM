// The gas lantern in a guard's hand (R5): it hangs straight down however the arm swings, and its light goes out while the
// guard lies unconscious or stunned. When his hand comes near the floor (he falls), the lantern tips over and lies on its
// side. The light warns the player where he is, and it really lights the way: the LightZone in front of the guard makes a
// player who stands in it easier to see. It goes out together with the flame.
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class HangingLantern : MonoBehaviour
    {
        [SerializeField] private GuardBrain brain;
        [SerializeField] private Light flame;
        [Tooltip("The pool of light in front of the guard.")]
        [SerializeField] private GameObject lightPool;
        [Tooltip("Hand height above the floor (metres) under which the lantern starts to tip over: about its own length.")]
        [SerializeField, Min(0.05f)] private float tipHeight = 0.4f;

        private void OnEnable() => brain.StateChanged += OnStateChanged;

        private void OnDisable() => brain.StateChanged -= OnStateChanged;

        private void OnStateChanged(string state)
        {
            bool burning = !brain.IsUnconscious && !brain.IsStunned;
            flame.enabled = burning;
            lightPool.SetActive(burning);
        }

        private void LateUpdate()
        {
            float height = transform.position.y - brain.transform.position.y;
            float tip = Mathf.Clamp01(1f - height / tipHeight) * 90f;
            transform.rotation = Quaternion.Euler(0f, brain.transform.eulerAngles.y, tip);
        }
    }
}
