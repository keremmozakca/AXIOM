// The guards' spoken lines (Faz 4: "guard barks", made with Piper TTS: English vctk, German mls, both CC BY 4.0). One entry per
// line the guard AI says (GuardBrain.Bark key, e.g. "guard.suspicious" = "Who's there?"), with one recording per voice, so guards with
// different voices say the same line, in English and in German. Made by setup step 25 from Audio/Voice/Guards.
using System;
using System.Collections.Generic;
using Axiom.Core;
using UnityEngine;

namespace Axiom.Audio
{
    [CreateAssetMenu(menuName = "AXIOM/Audio/Guard Voice Set", fileName = "GuardVoiceSet")]
    public class GuardVoiceSet : ScriptableObject
    {
        [Serializable]
        public struct Line
        {
            [Tooltip("The text key the guard AI barks, e.g. guard.suspicious.")]
            public string key;
            [Tooltip("One recording per voice.")]
            public AudioClip[] voices;
            [Tooltip("The same in German. Empty: the English recordings are used.")]
            public AudioClip[] german;
        }

        public Line[] lines = Array.Empty<Line>();
        [Min(1)] public int voiceCount = 3;

        private Dictionary<string, Line> byKey;

        public AudioClip Find(string key, int voice, Language language)
        {
            if (byKey == null)
            {
                byKey = new Dictionary<string, Line>();
                foreach (Line line in lines) byKey[line.key] = line;
            }
            if (!byKey.TryGetValue(key, out Line found)) return null;
            AudioClip[] clips = language == Language.German && found.german != null && found.german.Length > 0 ? found.german : found.voices;
            if (clips.Length == 0) return null;
            return clips[Mathf.Abs(voice) % clips.Length];
        }

        private void OnValidate() => byKey = null; // rebuilt after edits in the Inspector
    }
}
