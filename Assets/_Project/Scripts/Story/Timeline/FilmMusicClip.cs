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

        public ClipCaps clipCaps => ClipCaps.Blending; // needed for ease in and ease out

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<FilmMusicBehaviour>.Create(graph);
            FilmMusicBehaviour behaviour = playable.GetBehaviour();
            behaviour.music = music;
            behaviour.from = from;
            behaviour.volume = volume;
            return playable;
        }
    }

    public class FilmMusicBehaviour : PlayableBehaviour
    {
        public AudioClip music;
        public float from, volume;
    }
}
