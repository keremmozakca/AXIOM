// LAYERED MUSIC. One looping 2D AudioSource per alert level (Calm, Tense, Alarm), all started together and
// all routed to the mixer's Music group (so the Music slider controls them). Only the layer of the current
// level is audible; when AlertLevelManager.LevelChanged fires, the old layer fades out while the new one fades
// in over fadeSeconds. The fade uses unscaled time, so it also finishes while the game is paused.
// Without an AlertLevelManager (main menu) the Calm layer simply plays on its own.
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

        private int activeLayer;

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

        // Moves every layer's volume a step towards its target (full for the active layer, 0 for the rest).
        private void Update()
        {
            float step = Time.unscaledDeltaTime / fadeSeconds;
            for (int i = 0; i < layers.Length; i++)
            {
                float target = i == activeLayer ? layerVolumes[i] : 0f;
                layers[i].volume = Mathf.MoveTowards(layers[i].volume, target, step * layerVolumes[i]);
            }
        }
    }
}
