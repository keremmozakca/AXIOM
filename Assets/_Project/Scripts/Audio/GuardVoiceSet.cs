// The guards' spoken lines (Faz 4: "guard barks", made with Piper TTS, en_GB vctk voice, CC BY 4.0). One entry per
// line the guard AI says (GuardBrain.Bark text, e.g. "Who's there?"), with one recording per voice, so guards with
// different voices say the same line. Made by setup step 25 from Audio/Voice/Guards/VO_<key>_<speaker>.wav.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axiom.Audio
{
    [CreateAssetMenu(menuName = "AXIOM/Audio/Guard Voice Set", fileName = "GuardVoiceSet")]
    public class GuardVoiceSet : ScriptableObject
    {
        [Serializable]
        public struct Line
        {
            [Tooltip("Exactly the text the guard AI barks.")]
            public string text;
            [Tooltip("One recording per voice.")]
            public AudioClip[] voices;
        }

        public Line[] lines = Array.Empty<Line>();
        [Min(1)] public int voiceCount = 3;

        private Dictionary<string, AudioClip[]> byText;

        public AudioClip Find(string text, int voice)
        {
            if (byText == null)
            {
                byText = new Dictionary<string, AudioClip[]>();
                foreach (Line line in lines) byText[line.text] = line.voices;
            }
            if (!byText.TryGetValue(text, out AudioClip[] clips) || clips.Length == 0) return null;
            return clips[Mathf.Abs(voice) % clips.Length];
        }

        private void OnValidate() => byText = null; // rebuilt after edits in the Inspector
    }
}
