// A name above a line of text, shown and hidden by the Timeline's DialogueTrack: the dialogue box at the bottom of the screen
// (prologue), in the opening film Lucian's thoughts (no name) and the name cards (name and role), in the closing film the manifesto.
using System;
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

        // For the voice (LineVoice): this box, the speaker's key and the line's key.
        public event Action<DialogueBoxView, string, string> LineShown;
        public event Action<DialogueBoxView> LineHidden;

        private void Awake() => group.alpha = 0f;

        public void Show(string speakerKey, string lineKey)
        {
            if (speakerLabel != null) speakerLabel.Show(speakerKey);
            lineLabel.Show(lineKey);
            FadeTo(1f);
            LineShown?.Invoke(this, speakerKey, lineKey);
        }

        public void Hide()
        {
            FadeTo(0f);
            LineHidden?.Invoke(this);
        }

        private void FadeTo(float alpha)
        {
            if (this == null) return; // the scene is being left
            StopAllCoroutines();
            if (fadeSeconds > 0f && isActiveAndEnabled) StartCoroutine(Fade(alpha));
            else group.alpha = alpha;
        }

        // Real time: the victory screen stops the game's clock while the last line of a skipped film is still fading.
        private IEnumerator Fade(float alpha)
        {
            while (!Mathf.Approximately(group.alpha, alpha))
            {
                group.alpha = Mathf.MoveTowards(group.alpha, alpha, Time.unscaledDeltaTime / fadeSeconds);
                yield return null;
            }
        }
    }
}
