// HUD note reader (REDESIGN_PLAN §9.3): when the player reads one of Lenz's notes, its text appears in a paper card
// in the middle of the screen for a few seconds (real time, so it also counts while paused) and then fades out.
// Opened by NoteText when its ObjectiveInteractable is used; nothing polls it.
using System.Collections;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class NoteView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private TextMeshProUGUI bodyLabel;
        [SerializeField, Min(1f)] private float seconds = 9f;
        [SerializeField, Min(0.05f)] private float fadeSeconds = 0.6f;

        private void Awake() => group.alpha = 0f;

        public void Show(string title, string body)
        {
            titleLabel.text = title;
            bodyLabel.text = body;
            StopAllCoroutines();
            StartCoroutine(ShowThenFade());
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
