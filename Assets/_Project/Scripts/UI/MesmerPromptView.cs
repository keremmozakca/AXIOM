// HUD Mesmer prompt (above the interact prompt): what pressing Q would do to the guard in eye contact,
// "[Q]   MESMER: OPEN THE DOOR" / "SEARCH THERE" / "FORGET AND SLEEP" / "FORGET"; or the reason why it does nothing now
// ("ALREADY USED ON THIS PERSON", "TOO LATE, ALREADY ALARMED", "NO EYE CONTACT", "LENS EMPTY"). Hidden when there is no target. Updates only on MesmerLens.TargetChanged
// and the belt's ChargesChanged (nothing is polled).
using Axiom.Core;
using Axiom.Gadgets;
using UnityEngine;

namespace Axiom.UI
{
    public class MesmerPromptView : MonoBehaviour
    {
        [SerializeField] private MesmerLens lens;
        [SerializeField] private GadgetBelt belt;
        [SerializeField] private GadgetData lensData;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private LocalizedText label;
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
            label.Label.color = !lens.IsReady || empty ? usedColour : readyColour;
            if (empty) label.Show("mesmer.blocked", new TextKey("mesmer.empty"));
            else if (!lens.IsReady) label.Show("mesmer.blocked", new TextKey(ReasonKey(lens.Block)));
            else label.Show("mesmer.ready", new TextKey(OrderKey(lens.PendingOrder)));
        }

        private static string OrderKey(MesmerOrder order) => order switch
        {
            MesmerOrder.OpenDoor => "mesmer.open_door",
            MesmerOrder.SearchThere => "mesmer.search_there",
            MesmerOrder.Forget => "mesmer.forget",
            _ => "mesmer.forget_and_sleep",
        };

        private static string ReasonKey(MesmerBlock block) => block switch
        {
            MesmerBlock.AlreadyCommanded => "mesmer.used",
            MesmerBlock.Alarmed => "mesmer.alarmed",
            _ => "mesmer.no_eyes",
        };
    }
}
