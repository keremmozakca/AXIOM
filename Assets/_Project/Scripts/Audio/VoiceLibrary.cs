// The recordings of the story's spoken lines, found by the key of their text (AXIOM_Texts.csv), one per language. A language
// without a recording speaks English and has its own subtitles. Filled by setup step 25 from Audio/Voice/Lines/<EN|DE>/VO_<key>.wav,
// which Tools/Audio/make_voices.py makes. (The guards' barks have their own GuardVoiceSet: three voices per line.)
using System;
using System.Collections.Generic;
using Axiom.Core;
using UnityEngine;

namespace Axiom.Audio
{
    [CreateAssetMenu(menuName = "AXIOM/Audio/Voice Library", fileName = "VoiceLibrary")]
    public class VoiceLibrary : ScriptableObject
    {
        [Serializable]
        public struct Line
        {
            [Tooltip("Text key, e.g. prologue.welcome.")]
            public string key;
            public AudioClip english;
            [Tooltip("Empty: the English recording is used.")]
            public AudioClip german;
        }

        public Line[] lines = Array.Empty<Line>();

        private Dictionary<string, Line> byKey;

        public AudioClip Find(string key, Language language)
        {
            if (byKey == null)
            {
                byKey = new Dictionary<string, Line>();
                foreach (Line entry in lines) byKey[entry.key] = entry;
            }
            if (string.IsNullOrEmpty(key) || !byKey.TryGetValue(key, out Line line)) return null;
            return language == Language.German && line.german != null ? line.german : line.english;
        }

        private void OnValidate() => byKey = null; // rebuilt after edits in the Inspector
    }
}
