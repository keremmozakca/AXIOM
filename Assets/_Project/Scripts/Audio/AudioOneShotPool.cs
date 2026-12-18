// A pool of 3D AudioSources that is pre-placed in the scene (Audio/OneShotPool), so playing a sound somewhere
// never creates objects at runtime. Play moves a free source to the position and plays the sound there.
// If every source is busy, the one used longest ago is taken over (its sound is cut off).
using UnityEngine;

namespace Axiom.Audio
{
    public class AudioOneShotPool : MonoBehaviour
    {
        [SerializeField] private AudioSource[] sources;

        private int next;

        public void Play(SoundSet sound, Vector3 position, float volumeScale = 1f)
        {
            if (sound == null || sound.IsEmpty || sources.Length == 0) return;
            AudioSource source = TakeSource();
            source.transform.position = position;
            sound.PlayOn(source, volumeScale);
        }

        private AudioSource TakeSource()
        {
            for (int i = 0; i < sources.Length; i++)
            {
                AudioSource candidate = sources[(next + i) % sources.Length];
                if (candidate.isPlaying) continue;
                next = (next + i + 1) % sources.Length;
                return candidate;
            }
            AudioSource oldest = sources[next];
            next = (next + 1) % sources.Length;
            oldest.Stop();
            return oldest;
        }
    }
}
