// The player's volume settings: one channel per settings slider (Master, Music, Effects, Voice).
// Each channel drives one exposed AudioMixer parameter and is saved in PlayerPrefs, so the choice survives
// scene changes and restarts. Sliders work in 0..1 ("how loud"); the mixer wants decibels, so the value is
// converted with 20 * log10(volume): 1 = 0 dB (unchanged), 0.5 = -6 dB, 0 = -80 dB (silent).
using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Axiom.Audio
{
    [CreateAssetMenu(fileName = "VolumeSettings", menuName = "AXIOM/Audio/Volume Settings")]
    public class VolumeSettings : ScriptableObject
    {
        [Serializable]
        public struct Channel
        {
            [Tooltip("Key of the slider's name in AXIOM_Texts.csv.")]
            public string labelKey;
            [Tooltip("Exposed parameter name in the mixer, e.g. MusicVolume.")]
            public string exposedParameter;
            [Range(0f, 1f)] public float defaultVolume;
        }

        private const float MinVolume = 0.0001f; // = -80 dB, the mixer's silence

        [SerializeField] private AudioMixer mixer;
        [SerializeField] private Channel[] channels;

        public int Count => channels.Length;

        public string LabelKey(int index) => channels[index].labelKey;

        public float GetVolume(int index) =>
            PlayerPrefs.GetFloat(Key(index), channels[index].defaultVolume);

        public void SetVolume(int index, float volume)
        {
            PlayerPrefs.SetFloat(Key(index), volume);
            Apply(index, volume);
        }

        // Called once per scene (VolumeStartup.Start) so the saved values reach the mixer.
        public void ApplyAll()
        {
            for (int i = 0; i < channels.Length; i++) Apply(i, GetVolume(i));
        }

        private void Apply(int index, float volume) =>
            mixer.SetFloat(channels[index].exposedParameter, Mathf.Log10(Mathf.Max(volume, MinVolume)) * 20f);

        private string Key(int index) => "volume." + channels[index].exposedParameter;
    }
}
