// A gadget charge lying in the level (trigger). When the player walks into it, it adds charges to the
// player's GadgetBelt and hides itself. If the belt is already full it stays, so it is not wasted.
using Axiom.Gadgets;
using UnityEngine;

namespace Axiom.World
{
    public class Pickup : MonoBehaviour
    {
        [SerializeField] private GadgetData gadget;
        [SerializeField, Min(1)] private int amount = 1;

        // A trigger event, not per-frame code: the one-off TryGetComponent here is fine.
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") || !other.TryGetComponent(out GadgetBelt belt)) return;
            if (belt.AddCharges(gadget, amount)) gameObject.SetActive(false);
        }
    }
}
