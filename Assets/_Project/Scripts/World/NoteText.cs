// The words written on a note (Lenz's notes, REDESIGN_PLAN §9.3). Sits next to the note's ObjectiveInteractable
// (READ NOTES) and shows its text on the HUD's NoteView when the note is picked up.
using Axiom.UI;
using UnityEngine;

namespace Axiom.World
{
    [RequireComponent(typeof(ObjectiveInteractable))]
    public class NoteText : MonoBehaviour
    {
        [SerializeField] private ObjectiveInteractable source;
        [SerializeField] private NoteView view;
        [SerializeField] private string title = "Note";
        [SerializeField, TextArea(3, 6)] private string body;

        private void OnEnable() => source.Used += OnUsed;

        private void OnDisable() => source.Used -= OnUsed;

        private void OnUsed()
        {
            if (view != null) view.Show(title, body);
        }
    }
}
