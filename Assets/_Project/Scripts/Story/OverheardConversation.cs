// OVERHEARD CONVERSATION — the player walks past a room and hears the people inside (REDESIGN_PLAN §9.4, the
// meeting room: an officer pressing two professors about HELIOS). An invisible trigger box; the first time the
// player enters it, the lines play one after another on the prologue's dialogue box, then the box hides.
// It breaks off (or does not begin) as soon as the guard who takes part is no longer calm: nobody goes on with a meeting
// while he shoots. Plays once per run. The lines and their reading times are set in the Inspector (or by the setup tool).
using System;
using System.Collections;
using Axiom.AI.Guard;
using UnityEngine;

namespace Axiom.Story
{
    [RequireComponent(typeof(BoxCollider))]
    public class OverheardConversation : MonoBehaviour
    {
        [Serializable]
        public struct Line
        {
            [Tooltip("Text keys, e.g. speaker.officer and meeting.week.")]
            public string speakerKey, lineKey;
            [Min(1f)] public float seconds;
        }

        [SerializeField] private DialogueBoxView view;
        [Tooltip("The guard who speaks. When he notices something, the conversation stops.")]
        [SerializeField] private GuardBrain guard;
        [SerializeField] private Line[] lines = Array.Empty<Line>();
        [Tooltip("Pause between two lines (seconds).")]
        [SerializeField, Min(0f)] private float gap = 0.4f;

        private bool played;
        private Coroutine talk;

        private void OnEnable()
        {
            if (guard != null) guard.StateChanged += OnGuardStateChanged;
        }

        private void OnDisable()
        {
            if (guard != null) guard.StateChanged -= OnGuardStateChanged;
        }

        private void OnGuardStateChanged(string state)
        {
            if (talk == null || guard.IsCalm) return;
            StopCoroutine(talk);
            talk = null;
            view.Hide();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (played || view == null || !other.CompareTag("Player")) return;
            if (guard != null && !guard.IsCalm) return; // he is busy: another try on the next visit
            played = true;
            talk = StartCoroutine(Play());
        }

        private IEnumerator Play()
        {
            foreach (Line line in lines)
            {
                view.Show(line.speakerKey, line.lineKey);
                yield return new WaitForSeconds(line.seconds);
                view.Hide();
                yield return new WaitForSeconds(gap);
            }
            talk = null;
        }
    }
}
