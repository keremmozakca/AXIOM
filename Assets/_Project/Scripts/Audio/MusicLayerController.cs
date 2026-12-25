// LAYERED MUSIC. One looping 2D AudioSource per alert level (Calm, Tense, Alarm), all started together and
// all routed to the mixer's Music group (so the Music slider controls them). Only the layer of the current
// level is audible; when AlertLevelManager.LevelChanged fires, the old layer fades out while the new one fades
// in over fadeSeconds. The fade uses unscaled time, so it also finishes while the game is paused.
// Without an AlertLevelManager (main menu) the Calm layer simply plays on its own.
// Silence(true) is for the opening film, which has its own music: all layers off until Silence(false).
// Hold(level, seconds) keeps at least that layer for a while (the mask moment holds Tense), unless the alert
// level is already higher.
// EndCalmly is for the newspaper after the closing film: only the Calm layer from now on, whatever the alert level was.
// UnderSpeech is set by LineVoice while somebody speaks: the music steps back so that the words are understood.
using Axiom.AI;
using Axiom.Core;
using UnityEngine;

namespace Axiom.Audio
{
    public class MusicLayerController : MonoBehaviour
    {
        [Tooltip("Optional. Leave empty in the main menu.")]
        [SerializeField] private AlertLevelManager alertLevel;
        [Tooltip("One source per AlertLevel, in order: Calm, Tense, Alarm.")]
        [SerializeField] private AudioSource[] layers;
        [Tooltip("Full volume of each layer, same order (some tracks are mastered louder than others).")]
        [SerializeField] private float[] layerVolumes = { 0.8f, 0.8f, 0.8f };
        [SerializeField, Min(0.1f)] private float fadeSeconds = 2.5f;

        [Tooltip("Part of the volume that is left while a line of the story is spoken.")]
        [SerializeField, Range(0f, 1f)] private float volumeUnderSpeech = 0.45f;

        public bool UnderSpeech { get; set; }

        private int activeLayer;
        private int heldLayer;
        private float holdUntil; // unscaled time
        private bool silent;

        private void OnEnable()
        {
            if (alertLevel != null) alertLevel.LevelChanged += OnLevelChanged;
        }

        private void OnDisable()
        {
            if (alertLevel != null) alertLevel.LevelChanged -= OnLevelChanged;
        }

        private void Start()
        {
            activeLayer = alertLevel != null ? (int)alertLevel.Level : (int)AlertLevel.Calm;
            for (int i = 0; i < layers.Length; i++)
            {
                layers[i].volume = i == activeLayer ? layerVolumes[i] : 0f;
                layers[i].Play();
            }
        }

        private void OnLevelChanged(AlertLevel level) => activeLayer = Mathf.Min((int)level, layers.Length - 1);

        public void Silence(bool on)
        {
            silent = on;
            if (!on) return; // the layer fades in again
            foreach (AudioSource layer in layers) layer.volume = 0f;
        }

        public void EndCalmly()
        {
            if (alertLevel != null) alertLevel.LevelChanged -= OnLevelChanged;
            activeLayer = (int)AlertLevel.Calm;
            holdUntil = 0f;
            Silence(false);
        }

        public void Hold(AlertLevel level, float seconds)
        {
            heldLayer = Mathf.Min((int)level, layers.Length - 1);
            holdUntil = Time.unscaledTime + seconds;
        }

        // Moves every layer's volume a step towards its target (full for the active layer, 0 for the rest).
        private void Update()
        {
            float step = Time.unscaledDeltaTime / fadeSeconds;
            if (UnderSpeech) step *= 4f; // out of the way before the second word
            float speech = UnderSpeech ? volumeUnderSpeech : 1f;
            int audible = Time.unscaledTime < holdUntil ? Mathf.Max(activeLayer, heldLayer) : activeLayer;
            for (int i = 0; i < layers.Length; i++)
            {
                float target = i == audible && !silent ? layerVolumes[i] * speech : 0f;
                layers[i].volume = Mathf.MoveTowards(layers[i].volume, target, step * layerVolumes[i]);
            }
        }
    }
}
