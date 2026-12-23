// A name above a line of text, shown and hidden by the Timeline's DialogueTrack: the dialogue box at the bottom of the screen
// (prologue), and in the opening film Lucian's thoughts (no name) and the name cards (name and role).
using System.Collections;
using Axiom.UI;
using UnityEngine;

namespace Axiom.Story
{
    public class DialogueBoxView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [Tooltip("Optional.")]
        [SerializeField] private LocalizedText speakerLabel;
        [SerializeField] private LocalizedText lineLabel;
        [Tooltip("0 = appears and disappears at once.")]
        [SerializeField, Min(0f)] private float fadeSeconds;

        private void Awake() => group.alpha = 0f;

        public void Show(string speakerKey, string lineKey)
        {
            if (speakerLabel != null) speakerLabel.Show(speakerKey);
            lineLabel.Show(lineKey);
            FadeTo(1f);
        }

        public void Hide() => FadeTo(0f);

        private void FadeTo(float alpha)
        {
            if (this == null) return; // the scene is being left
            StopAllCoroutines();
            if (fadeSeconds > 0f && isActiveAndEnabled) StartCoroutine(Fade(alpha));
            else group.alpha = alpha;
        }

        private IEnumerator Fade(float alpha)
        {
            while (!Mathf.Approximately(group.alpha, alpha))
            {
                group.alpha = Mathf.MoveTowards(group.alpha, alpha, Time.deltaTime / fadeSeconds);
                yield return null;
            }
        }
    }
}
