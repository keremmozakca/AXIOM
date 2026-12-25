// LOUDSPEAKER ANNOUNCER — Colonel Kessler on the Academy's loudspeakers (GDD: after the prologue he is only heard). When the
// player finishes one of the objectives in the list, the line that belongs to it is shown on the dialogue box a moment later;
// LineVoice speaks it. After a restart from a checkpoint (instant) nothing is repeated.
using System;
using System.Collections;
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.Story
{
    public class LoudspeakerAnnouncer : MonoBehaviour
    {
        [Serializable]
        public struct Announcement
        {
            [Tooltip("Said when this objective is done.")]
            public ObjectiveData after;
            public string lineKey;
            [Tooltip("Reading time; setup step 25 makes it at least as long as the recording.")]
            [Min(1f)] public float seconds;
        }

        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private DialogueBoxView view;
        [SerializeField] private string speakerKey = "speaker.kessler";
        [SerializeField] private Announcement[] announcements = Array.Empty<Announcement>();
        [Tooltip("Seconds between the deed and the loudspeaker.")]
        [SerializeField, Min(0f)] private float delay = 2.5f;

        private void OnEnable() => objectives.ObjectiveCompleted += OnObjectiveCompleted;

        private bool speaking;

        // Switched off for the closing film: he must not go on talking into it.
        private void OnDisable()
        {
            objectives.ObjectiveCompleted -= OnObjectiveCompleted;
            if (speaking && gameObject.scene.isLoaded) view.Hide();
            speaking = false;
        }

        private void OnObjectiveCompleted(ObjectiveData objective, bool instant)
        {
            if (instant) return;
            foreach (Announcement announcement in announcements)
            {
                if (announcement.after != objective) continue;
                StopAllCoroutines(); // the newest one counts
                StartCoroutine(Announce(announcement));
                return;
            }
        }

        private IEnumerator Announce(Announcement announcement)
        {
            yield return new WaitForSeconds(delay);
            speaking = true;
            view.Show(speakerKey, announcement.lineKey);
            yield return new WaitForSeconds(announcement.seconds);
            view.Hide();
            speaking = false;
        }
    }
}
