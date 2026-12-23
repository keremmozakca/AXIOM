// The dialogue box at the bottom of the screen (prologue): the speaker's name in gold above the line in paper
// white. Shown and hidden by the Timeline's DialogueTrack.
using Axiom.UI;
using UnityEngine;

namespace Axiom.Story
{
    public class DialogueBoxView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private LocalizedText speakerLabel;
        [SerializeField] private LocalizedText lineLabel;

        private void Awake() => Hide();

        public void Show(string speakerKey, string lineKey)
        {
            speakerLabel.Show(speakerKey);
            lineLabel.Show(lineKey);
            group.alpha = 1f;
        }

        public void Hide() => group.alpha = 0f;
    }
}
