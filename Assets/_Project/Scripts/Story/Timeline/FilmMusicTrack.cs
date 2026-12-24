// Timeline track for the opening film's music. Unity's own audio track goes on playing while the game is paused, and then the
// beats no longer fall on the cuts; this one keeps the music on the film's clock:
//   the bound AudioSource plays the clip from the second that belongs to the playhead, louder and softer with the clip's ease in
//   and ease out; it steps back under the spoken lines (softer and muffled), stands still while the film stands still, and is set right when it is more than MaxDrift away.
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.Story
{
    [TrackColor(0.45f, 0.75f, 0.45f)]
    [TrackBindingType(typeof(AudioSource))]
    [TrackClipType(typeof(FilmMusicClip))]
    public class FilmMusicTrack : TrackAsset
    {
        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) =>
            ScriptPlayable<FilmMusicMixer>.Create(graph, inputCount);
    }

    public class FilmMusicMixer : PlayableBehaviour
    {
        private const float MaxDrift = 0.25f; // seconds

        private const float AllHeard = 22000f; // Hz

        private AudioSource source;
        private AudioLowPassFilter muffle;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (!Application.isPlaying) return;
            if (source == null)
            {
                source = playerData as AudioSource;
                if (source == null) return;
                muffle = source.GetComponent<AudioLowPassFilter>(); // once: the track keeps its source
            }
            for (int i = 0; i < playable.GetInputCount(); i++)
            {
                float weight = playable.GetInputWeight(i);
                if (weight <= 0f) continue;
                var input = (ScriptPlayable<FilmMusicBehaviour>)playable.GetInput(i);
                Follow(input.GetBehaviour(), (float)input.GetTime(), weight, info.deltaTime > 0f);
                return;
            }
            if (source.isPlaying) source.Stop();
        }

        private void Follow(FilmMusicBehaviour part, float time, float weight, bool running)
        {
            float under = part.UnderSpeech(time);
            source.volume = weight * part.volume * Mathf.Lerp(1f, part.volumeUnderSpeech, under);
            if (muffle != null) muffle.cutoffFrequency = AllHeard * Mathf.Pow(part.cutoffUnderSpeech / AllHeard, under); // even steps for the ear
            if (!running)
            {
                source.Pause();
                return;
            }
            float wanted = part.from + time;
            if (source.clip != part.music) source.clip = part.music;
            if (!source.isPlaying) source.Play();
            if (Mathf.Abs(source.time - wanted) > MaxDrift) source.time = wanted;
        }

        public override void OnPlayableDestroy(Playable playable)
        {
            if (source != null && Application.isPlaying) source.Stop();
        }
    }
}
