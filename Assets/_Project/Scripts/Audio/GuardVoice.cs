// GUARD VOICE — speaks the guard's barks out loud. Listens to GuardBrain.Barked (raised when a state starts: "Who's
// there?" on Suspicious, "Intruder! Stop right there!" on Chase...) and plays this guard's recording of that line
// from his own 3D AudioSource, so the player hears where he is. Each guard has a voice index (three voices). A new
// line cuts the one being spoken (the chase shout matters more than the "Who's there?" before it), but not faster
// than minimumGap, and the same line is not repeated within repeatCooldown. He speaks the language of the game.
using Axiom.AI.Guard;
using Axiom.Core;
using UnityEngine;

namespace Axiom.Audio
{
    public class GuardVoice : MonoBehaviour
    {
        [SerializeField] private GuardBrain brain;
        [SerializeField] private GuardVoiceSet voices;
        [SerializeField] private LanguageSettings language;
        [SerializeField] private AudioSource source;
        [Tooltip("Which of the voice set's voices this guard has.")]
        [SerializeField, Min(0)] private int voice;
        [Tooltip("Shortest time between two lines (a newer line cuts the older one).")]
        [SerializeField, Min(0f)] private float minimumGap = 0.4f;
        [Tooltip("Seconds before the same line may be said again (\"Take that!\" on every shot would be too much).")]
        [SerializeField, Min(0f)] private float repeatCooldown = 8f;

        private float nextLineTime;
        private string lastLine;
        private float lastLineTime = float.NegativeInfinity;

        private void OnEnable() => brain.Barked += OnBarked;

        private void OnDisable() => brain.Barked -= OnBarked;

        private void OnBarked(string line)
        {
            if (Time.time < nextLineTime) return;
            if (line == lastLine && Time.time - lastLineTime < repeatCooldown) return;
            AudioClip clip = voices.Find(line, voice, language.Current);
            if (clip == null) return;
            source.Stop();
            source.clip = clip;
            source.Play();
            lastLine = line;
            lastLineTime = Time.time;
            nextLineTime = Time.time + minimumGap;
        }
    }
}
