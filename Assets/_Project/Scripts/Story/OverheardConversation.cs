// OVERHEARD CONVERSATION — the player walks past a room and hears the people inside (REDESIGN_PLAN §9.4, the
// meeting room: an officer pressing two professors about HELIOS). An invisible trigger box; the first time the
// player enters it, the lines play one after another on the prologue's dialogue box, then the box hides.
// Plays once per run. The lines and their reading times are set in the Inspector (or by the setup tool).
using System;
using System.Collections;
using UnityEngine;

namespace Axiom.Story
{
    [RequireComponent(typeof(BoxCollider))]
    public class OverheardConversation : MonoBehaviour
    {
        [Serializable]
        public struct Line
        {
            public string speaker;
            [TextArea(2, 4)] public string text;
            [Min(1f)] public float seconds;
        }

        [SerializeField] private DialogueBoxView view;
        [SerializeField] private Line[] lines = Array.Empty<Line>();
        [Tooltip("Pause between two lines (seconds).")]
        [SerializeField, Min(0f)] private float gap = 0.4f;

        private bool played;

        private void OnTriggerEnter(Collider other)
        {
            if (played || view == null || !other.CompareTag("Player")) return;
            played = true;
            StartCoroutine(Play());
        }

        private IEnumerator Play()
        {
            foreach (Line line in lines)
            {
                view.Show(line.speaker, line.text);
                yield return new WaitForSeconds(line.seconds);
                view.Hide();
                yield return new WaitForSeconds(gap);
            }
        }
    }
}
