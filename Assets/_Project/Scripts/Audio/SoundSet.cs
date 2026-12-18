// One kind of sound (e.g. "guard footstep"): a few recordings to pick from at random, plus how loud and how far
// it carries. Random clip + small random pitch means ten footsteps in a row never sound like a machine gun.
// minDistance: full volume up to here. maxDistance: fades out (logarithmic) until here.
using UnityEngine;

namespace Axiom.Audio
{
    [CreateAssetMenu(fileName = "SS_NewSound", menuName = "AXIOM/Audio/Sound Set")]
    public class SoundSet : ScriptableObject
    {
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volume = 1f;
        public Vector2 pitchRange = new Vector2(0.95f, 1.05f);
        [Min(0.1f)] public float minDistance = 1f;
        [Min(1f)] public float maxDistance = 25f;

        public bool IsEmpty => clips == null || clips.Length == 0;

        // volumeScale: 0..1 on top of the set's own volume (e.g. quieter walking steps than sprinting steps).
        public void PlayOn(AudioSource source, float volumeScale = 1f)
        {
            if (IsEmpty) return;
            source.pitch = Random.Range(pitchRange.x, pitchRange.y);
            source.minDistance = minDistance;
            source.maxDistance = maxDistance;
            source.PlayOneShot(clips[Random.Range(0, clips.Length)], volume * volumeScale);
        }
    }
}
