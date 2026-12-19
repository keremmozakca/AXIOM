// GADGET SELECTOR — turns the gadget-choice inputs into a choice on the GadgetBelt (ROADMAP 2.4):
//   1 / 2 / 3 (keyboard)            : that slot (slot 3 is kept for the Mesmer Lens, so it does nothing yet);
//   mouse wheel up / D-pad right    : next gadget;
//   mouse wheel down / D-pad left   : previous gadget.
// The belt fires SelectionChanged, which the HUD wheel and the gadget scripts follow.
using Axiom.Player;
using UnityEngine;

namespace Axiom.Gadgets
{
    public class GadgetSelector : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private GadgetBelt belt;

        private void OnEnable()
        {
            input.GadgetSlotPressed += belt.SelectIndex;
            input.NextGadgetPressed += belt.SelectNext;
            input.PreviousGadgetPressed += belt.SelectPrevious;
        }

        private void OnDisable()
        {
            input.GadgetSlotPressed -= belt.SelectIndex;
            input.NextGadgetPressed -= belt.SelectNext;
            input.PreviousGadgetPressed -= belt.SelectPrevious;
        }
    }
}
