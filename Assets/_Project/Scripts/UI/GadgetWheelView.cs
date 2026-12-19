// HUD GADGET WHEEL (bottom right, above the charges panel; GDD HUD table "gadget wheel and charges"): one slot
// per key 1-3 with the key number, the gadget's short name and its charges. The gadget in hand is framed in gold,
// the others in brass; a slot with no gadget yet (the Mesmer Lens, ROADMAP 3.6) is dark and shows a dash.
// Redraws only on GadgetBelt.SelectionChanged and ChargesChanged (nothing is polled).
using System;
using Axiom.Gadgets;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class GadgetWheelView : MonoBehaviour
    {
        [Serializable]
        public struct Slot
        {
            public UnityEngine.UI.Image frame;
            public TMP_Text nameLabel;
            public TMP_Text chargesLabel;
        }

        [SerializeField] private GadgetBelt belt;
        [SerializeField] private Slot[] slots = Array.Empty<Slot>();
        [SerializeField] private Color selectedColour = new Color(0.85f, 0.72f, 0.42f);
        [SerializeField] private Color normalColour = new Color(0.45f, 0.37f, 0.25f);
        [SerializeField] private Color emptyColour = new Color(0.17f, 0.18f, 0.19f);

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

        private void OnChargesChanged(GadgetData gadget, int current, int max)
        {
            for (int i = 0; i < slots.Length && i < belt.Gadgets.Count; i++)
            {
                if (belt.Gadgets[i] != gadget) continue;
                slots[i].nameLabel.text = string.IsNullOrEmpty(gadget.shortName) ? gadget.displayName : gadget.shortName;
                slots[i].chargesLabel.text = $"{current}/{max}";
            }
        }

        private void OnSelectionChanged(GadgetData selected)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                bool filled = i < belt.Gadgets.Count;
                slots[i].frame.color = !filled ? emptyColour : belt.Gadgets[i] == selected ? selectedColour : normalColour;
                if (filled) continue;
                slots[i].nameLabel.text = "-";
                slots[i].chargesLabel.text = string.Empty;
            }
        }
    }
}
