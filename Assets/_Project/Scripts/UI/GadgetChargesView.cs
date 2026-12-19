// HUD gadget panel (bottom right): the selected gadget's name and its charges, e.g. "ACOUSTIC RESONATOR  2 / 3".
// Updates only on GadgetBelt.ChargesChanged and SelectionChanged; the text turns grey when the gadget is empty.
using Axiom.Gadgets;
using UnityEngine;

namespace Axiom.UI
{
    public class GadgetChargesView : MonoBehaviour
    {
        [SerializeField] private GadgetBelt belt;
        [SerializeField] private GadgetData gadget;
        [SerializeField] private TMPro.TMP_Text nameLabel;
        [SerializeField] private TMPro.TMP_Text chargesLabel;
        [SerializeField] private Color readyColour = new Color(0.91f, 0.87f, 0.78f);
        [SerializeField] private Color emptyColour = new Color(0.5f, 0.5f, 0.5f);

        private void OnEnable()
        {
            belt.ChargesChanged += OnChargesChanged;
            belt.SelectionChanged += OnSelectionChanged;
        }

        private void OnDisable()
        {
            belt.ChargesChanged -= OnChargesChanged;
            belt.SelectionChanged -= OnSelectionChanged;
        }

        private void OnSelectionChanged(GadgetData selected)
        {
            if (selected == null) return;
            gadget = selected;
            OnChargesChanged(selected, belt.GetCharges(selected), selected.maxCharges);
        }

        private void OnChargesChanged(GadgetData changed, int current, int max)
        {
            if (changed != gadget) return;
            nameLabel.text = gadget.displayName.ToUpperInvariant();
            chargesLabel.text = $"{current} / {max}";
            chargesLabel.color = current > 0 ? readyColour : emptyColour;
        }
    }
}
