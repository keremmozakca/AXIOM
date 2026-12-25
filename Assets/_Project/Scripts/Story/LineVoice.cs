// LINE VOICE — says out loud what the story writes on the screen. It listens to the dialogue boxes (the two films, lecture,
// meeting room, loudspeaker) and to Lenz's notes; when one of them shows a line, the recording with the same key is played.
//   One line at a time : a new line cuts the old one, and a box that hides takes its voice with it (Enter skips the scene).
//                        A note may be spoken to its end after the paper has faded.
//   Where it comes from: from the mouth of the speaker if he stands in the scene (SpeakerSpot), else straight to both ears
//                        (Lucian's thoughts, the loudspeaker, the notes).
//   Pause              : the voice stands still with the game.
//   Music              : the game's music steps back while somebody speaks (the film's own music does it in FilmMusicTrack).
using System;
using Axiom.Audio;
using Axiom.Core;
using Axiom.UI;
using UnityEngine;

namespace Axiom.Story
{
    public class LineVoice : MonoBehaviour
    {
        [Serializable]
        public struct SpeakerSpot
        {
            [Tooltip("Key of the name in the dialogue box, e.g. speaker.lenz.")]
            public string speakerKey;
            [Tooltip("The person; the voice comes from mouthHeight above his feet.")]
            public Transform person;
        }

        [SerializeField] private VoiceLibrary library;
        [SerializeField] private LanguageSettings language;
        [SerializeField] private GameStateManager gameState;
        [SerializeField] private AudioSource source;
        [SerializeField] private MusicLayerController music;
        [SerializeField] private DialogueBoxView[] boxes = Array.Empty<DialogueBoxView>();
        [SerializeField] private NoteView note;
        [SerializeField] private SpeakerSpot[] speakers = Array.Empty<SpeakerSpot>();
        [SerializeField, Min(0f)] private float mouthHeight = 1.6f;
        [Tooltip("How much the place of a speaker is heard: 0 = like a thought, 1 = only from there.")]
        [SerializeField, Range(0f, 1f)] private float placeBlend = 0.75f;

        private DialogueBoxView speakingBox; // null while a note is read
        private Transform speaker;

        private void OnEnable()
        {
            foreach (DialogueBoxView box in boxes)
            {
                box.LineShown += OnLineShown;
                box.LineHidden += OnLineHidden;
            }
            note.NoteShown += OnNoteShown;
            gameState.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            foreach (DialogueBoxView box in boxes)
            {
                box.LineShown -= OnLineShown;
                box.LineHidden -= OnLineHidden;
            }
            note.NoteShown -= OnNoteShown;
            gameState.StateChanged -= OnStateChanged;
        }

        private void OnLineShown(DialogueBoxView box, string speakerKey, string lineKey)
        {
            if (!Say(lineKey, Find(speakerKey))) return;
            speakingBox = box;
        }

        private void OnLineHidden(DialogueBoxView box)
        {
            if (box == speakingBox) source.Stop();
        }

        private void OnNoteShown(string bodyKey)
        {
            if (Say(bodyKey, null)) speakingBox = null;
        }

        private bool Say(string key, Transform from)
        {
            AudioClip clip = library.Find(key, language.Current);
            if (clip == null) return false; // name cards have no voice
            speaker = from;
            source.Stop();
            source.clip = clip;
            source.spatialBlend = from != null ? placeBlend : 0f;
            Follow();
            source.Play();
            return true;
        }

        private Transform Find(string speakerKey)
        {
            foreach (SpeakerSpot spot in speakers)
                if (spot.speakerKey == speakerKey && spot.person != null && spot.person.gameObject.activeInHierarchy) return spot.person;
            return null;
        }

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.Playing || state == GameState.Closing) source.UnPause();
            else source.Pause();
        }

        private void Update()
        {
            music.UnderSpeech = source.isPlaying;
            if (source.isPlaying) Follow(); // Lenz speaks while he walks
        }

        private void Follow()
        {
            if (speaker != null) transform.position = speaker.position + Vector3.up * mouthHeight;
        }
    }
}
