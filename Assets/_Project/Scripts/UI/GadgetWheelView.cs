// HUD GADGET WHEEL (bottom right, above the charges panel; GDD HUD table "gadget wheel and charges"): one slot
// per key 1-3 with the key number, the gadget's picture, short name and charges. The gadget in hand is framed bright,
// the others dim; the picture of a gadget without charges is pale. A slot with no gadget is dark and shows a dash.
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
            public UnityEngine.UI.Image icon;
            public LocalizedText nameLabel;
            public TMP_Text chargesLabel;
        }

        [SerializeField] private GadgetBelt belt;
        [SerializeField] private Slot[] slots = Array.Empty<Slot>();
        [SerializeField] private Color selectedColour = Color.white;
        [SerializeField] private Color normalColour = new Color(0.55f, 0.53f, 0.5f);
        [SerializeField] private Color emptyColour = new Color(0.3f, 0.3f, 0.3f);
        [SerializeField, Range(0f, 1f)] private float noChargesOpacity = 0.3f;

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
                slots[i].icon.sprite = gadget.icon;
                slots[i].icon.color = new Color(1f, 1f, 1f, current > 0 ? 1f : noChargesOpacity);
                slots[i].nameLabel.Show(gadget.ShortNameKey);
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
                slots[i].icon.color = Color.clear;
                slots[i].nameLabel.Show("gadget.none");
                slots[i].chargesLabel.text = string.Empty;
            }
        }
    }
}
