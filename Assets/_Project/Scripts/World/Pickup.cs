// A spare gadget lying in the level in its open case (trigger). When the player walks up to it, it adds charges to the
// player's GadgetBelt, plays a click and takes the gadget (and its light) out of the case; the empty case stays.
// If the belt is already full the spare stays too, so it is not wasted.
using Axiom.Audio;
using Axiom.Gadgets;
using UnityEngine;

namespace Axiom.World
{
    public class Pickup : MonoBehaviour
    {
        [SerializeField] private GadgetData gadget;
        [SerializeField, Min(1)] private int amount = 1;
        [Tooltip("What disappears when it is taken: the model and its light.")]
        [SerializeField] private GameObject content;
        [SerializeField] private AudioOneShotPool audioPool;
        [SerializeField] private SoundSet takeSound;

        // A trigger event, not per-frame code: the one-off TryGetComponent here is fine.
        // Stay and not Enter: whoever stands here with a full belt and uses a charge gets the spare then.
        private void OnTriggerStay(Collider other)
        {
            if (!content.activeSelf || !other.CompareTag("Player") || !other.TryGetComponent(out GadgetBelt belt)) return;
            if (!belt.AddCharges(gadget, amount)) return;
            content.SetActive(false);
            if (audioPool != null) audioPool.Play(takeSound, transform.position);
        }
    }
}
