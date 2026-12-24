// One FilmMusicTrack clip: which piece, from which second of it and how loud. The fades are the clip's ease in and ease out.
using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.Story
{
    [Serializable]
    public class FilmMusicClip : PlayableAsset, ITimelineClipAsset
    {
        public AudioClip music;
        [Tooltip("Second of the piece at the start of this clip.")]
        public float from;
        [Range(0f, 1f)] public float volume = 0.8f;
        [Tooltip("While somebody speaks (seconds from the start of this clip: from, to) the music steps back.")]
        public Vector2[] spoken = Array.Empty<Vector2>();
        [Range(0f, 1f)] public float volumeUnderSpeech = 0.1f;
        [Tooltip("Hz. Under speech only the deep part of the music is left, as if it came through a wall: it stays, but covers no word.")]
        [Range(200f, 22000f)] public float cutoffUnderSpeech = 600f;

        public ClipCaps clipCaps => ClipCaps.Blending; // needed for ease in and ease out

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<FilmMusicBehaviour>.Create(graph);
            FilmMusicBehaviour behaviour = playable.GetBehaviour();
            behaviour.music = music;
            behaviour.from = from;
            behaviour.volume = volume;
            behaviour.spoken = spoken;
            behaviour.volumeUnderSpeech = volumeUnderSpeech;
            behaviour.cutoffUnderSpeech = cutoffUnderSpeech;
            return playable;
        }
    }

    public class FilmMusicBehaviour : PlayableBehaviour
    {
        public AudioClip music;
        public float from, volume, volumeUnderSpeech, cutoffUnderSpeech;
        public Vector2[] spoken;

        // 0 between the lines, 1 under them, and a soft way between both.
        public float UnderSpeech(float time)
        {
            const float fade = 0.35f;
            float under = 0f;
            foreach (Vector2 line in spoken)
                under = Mathf.Max(under, Mathf.Clamp01(Mathf.Min(time - line.x, line.y - time) / fade + 1f));
            return under;
        }
    }
}
