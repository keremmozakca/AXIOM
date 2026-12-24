// HUD note reader (REDESIGN_PLAN §9.3): when the player reads one of Lenz's notes, its text appears in a paper card
// in the middle of the screen for a few seconds (real time, so it also counts while paused) and then fades out.
// Opened by NoteText when its ObjectiveInteractable is used; nothing polls it.
using System;
using System.Collections;
using UnityEngine;

namespace Axiom.UI
{
    public class NoteView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private LocalizedText titleLabel;
        [SerializeField] private LocalizedText bodyLabel;
        [SerializeField, Min(1f)] private float seconds = 9f;
        [SerializeField, Min(0.05f)] private float fadeSeconds = 0.6f;

        public event Action<string> NoteShown; // the body's key, for the voice

        private void Awake() => group.alpha = 0f;

        public void Show(string titleKey, string bodyKey)
        {
            titleLabel.Show(titleKey);
            bodyLabel.Show(bodyKey);
            StopAllCoroutines();
            StartCoroutine(ShowThenFade());
            NoteShown?.Invoke(bodyKey);
        }

        private IEnumerator ShowThenFade()
        {
            group.alpha = 1f;
            yield return new WaitForSecondsRealtime(seconds);
            for (float t = 0f; t < fadeSeconds; t += Time.unscaledDeltaTime)
            {
                group.alpha = 1f - t / fadeSeconds;
                yield return null;
            }
            group.alpha = 0f;
        }
    }
}
