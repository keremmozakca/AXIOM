// HUD Mesmer prompt (above the interact prompt): what pressing Q would do to the guard in eye contact,
// "[Q]   MESMER: OPEN THE DOOR" / "SEARCH THERE" / "FORGET AND SLEEP" / "FORGET"; or the reason why it does nothing now
// ("ALREADY USED ON THIS PERSON", "TOO LATE, ALREADY ALARMED", "NO EYE CONTACT", "LENS EMPTY"). Hidden when there is no target. Updates only on MesmerLens.TargetChanged
// and the belt's ChargesChanged (nothing is polled).
using Axiom.Core;
using Axiom.Gadgets;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class MesmerPromptView : MonoBehaviour
    {
        [SerializeField] private MesmerLens lens;
        [SerializeField] private GadgetBelt belt;
        [SerializeField] private GadgetData lensData;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private Color readyColour = new Color(0.95f, 0.78f, 0.35f);
        [SerializeField] private Color usedColour = new Color(0.55f, 0.55f, 0.55f);

        private void OnEnable()
        {
            lens.TargetChanged += OnTargetChanged;
            belt.ChargesChanged += OnChargesChanged;
            Redraw();
        }

        private void OnDisable()
        {
            lens.TargetChanged -= OnTargetChanged;
            belt.ChargesChanged -= OnChargesChanged;
        }

        private void OnTargetChanged(ICommandable target, MesmerOrder order) => Redraw();

        private void OnChargesChanged(GadgetData gadget, int current, int max)
        {
            if (gadget == lensData) Redraw();
        }

        private void Redraw()
        {
            ICommandable target = lens.Target;
            group.alpha = target != null ? 1f : 0f;
            if (target == null) return;
            bool empty = belt.GetCharges(lensData) <= 0;
            label.color = !lens.IsReady || empty ? usedColour : readyColour;
            label.text = empty ? "MESMER: LENS EMPTY"
                : !lens.IsReady ? $"MESMER: {ReasonText(lens.Block)}"
                : $"[Q]   MESMER: {OrderText(lens.PendingOrder)}";
        }

        private static string OrderText(MesmerOrder order) => order switch
        {
            MesmerOrder.OpenDoor => "OPEN THE DOOR",
            MesmerOrder.SearchThere => "SEARCH THERE",
            MesmerOrder.Forget => "FORGET",
            _ => "FORGET AND SLEEP",
        };

        private static string ReasonText(MesmerBlock block) => block switch
        {
            MesmerBlock.AlreadyCommanded => "ALREADY USED ON THIS PERSON",
            MesmerBlock.Alarmed => "TOO LATE, ALREADY ALARMED",
            _ => "NO EYE CONTACT",
        };
    }
}
