// The words written on a note (Lenz's notes, REDESIGN_PLAN §9.3). Sits next to the note's ObjectiveInteractable
// (READ NOTE) and shows its text, found by its key, on the HUD's NoteView when the note is picked up.
using Axiom.UI;
using UnityEngine;

namespace Axiom.World
{
    [RequireComponent(typeof(ObjectiveInteractable))]
    public class NoteText : MonoBehaviour
    {
        [SerializeField] private ObjectiveInteractable source;
        [SerializeField] private NoteView view;
        [SerializeField] private string titleKey = "note.title";
        [SerializeField] private string bodyKey;

        private void OnEnable() => source.Used += OnUsed;

        private void OnDisable() => source.Used -= OnUsed;

        private void OnUsed()
        {
            if (view != null) view.Show(titleKey, bodyKey);
        }
    }
}
