// FILM SOUND CHECK — is the voice understood over the music? Part of AXIOM/Debug/Check Opening and Check Closing, which play the film from its
// first to its last second. While a line is spoken, the voice and everything else that sounds straight in the ears (music, room
// tone) are added up between 300 and 4000 Hz, where speech is understood. The voice must be MinFront decibels stronger; and
// between the lines the music must be back.
using System.Linq;
using Axiom.Story;
using UnityEngine;

namespace Axiom.EditorTools
{
    public class FilmSoundCheck
    {
        private const float MinFront = 10f;

        private readonly AudioSource voice = Object.FindFirstObjectByType<LineVoice>().GetComponent<AudioSource>();
        private readonly AudioSource[] others = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        private readonly float[] spectrum = new float[2048];
        private readonly (float start, float end, string key)[] lines;
        private readonly float[] voicePower, restPower;
        private float loudestMusic, next;

        public FilmSoundCheck((float start, float end, string key)[] lines)
        {
            this.lines = lines;
            voicePower = new float[lines.Length];
            restPower = new float[lines.Length];
        }

        // While the film runs; ten times a second is enough.
        public void Listen(float time)
        {
            if (time < next) return;
            next = time + 0.1f;
            AudioSource[] heard = others.Where(o => o != voice && o.isPlaying && o.volume > 0f && o.spatialBlend == 0f).ToArray();
            int line = System.Array.FindIndex(lines, l => time >= l.start && time < l.end);
            if (line < 0 || !voice.isPlaying)
            {
                loudestMusic = Mathf.Max(loudestMusic, heard.Select(o => o.volume).DefaultIfEmpty(0f).Max());
                return;
            }
            voicePower[line] += Power(voice);
            restPower[line] += heard.Sum(Power);
        }

        public void Report()
        {
            float[] front = voicePower.Select((power, i) => 10f * Mathf.Log10((power + 1e-12f) / (restPower[i] + 1e-12f))).ToArray();
            string all = string.Join(", ", front.Select((dB, i) => $"{lines[i].key.Substring(8)} {dB:0}"));
            PlayCheck.Report("the voice is in front of the music", front.Min() > MinFront, $"dB: {all}");
            PlayCheck.Report("the music comes back between the lines", loudestMusic > 0.6f, $"volume up to {loudestMusic:0.00}");
        }

        private float Power(AudioSource source)
        {
            source.GetSpectrumData(spectrum, 0, FFTWindow.Hanning);
            float bin = AudioSettings.outputSampleRate * 0.5f / spectrum.Length, sum = 0f;
            for (int i = (int)(300f / bin); i < (int)(4000f / bin); i++) sum += spectrum[i] * spectrum[i];
            return sum;
        }
    }
}
