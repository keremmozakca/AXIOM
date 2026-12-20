// The dialogue box at the bottom of the screen (prologue): the speaker's name in gold above the line in paper
// white. Shown and hidden by the Timeline's DialogueTrack.
using TMPro;
using UnityEngine;

namespace Axiom.Story
{
    public class DialogueBoxView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TextMeshProUGUI speakerLabel;
        [SerializeField] private TextMeshProUGUI lineLabel;

        private void Awake() => Hide();

        public void Show(string speaker, string line)
        {
            speakerLabel.text = speaker;
            lineLabel.text = line;
            group.alpha = 1f;
        }

        public void Hide() => group.alpha = 0f;
    }
}
