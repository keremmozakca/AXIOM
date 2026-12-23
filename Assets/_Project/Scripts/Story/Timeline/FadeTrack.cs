// Timeline track that shows and hides a part of the screen (black, the black bars, the title). While the playhead is inside a clip
// the bound CanvasGroup is visible; the clip's ease in and ease out are the fades. Without a clip it is invisible.
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.Story
{
    [TrackColor(0.25f, 0.25f, 0.28f)]
    [TrackBindingType(typeof(CanvasGroup))]
    [TrackClipType(typeof(FadeClip))]
    public class FadeTrack : TrackAsset
    {
        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) =>
            ScriptPlayable<FadeMixer>.Create(graph, inputCount);
    }

    public class FadeMixer : PlayableBehaviour
    {
        private CanvasGroup group;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            group = playerData as CanvasGroup;
            if (group == null) return;
            float alpha = 0f;
            for (int i = 0; i < playable.GetInputCount(); i++) alpha += playable.GetInputWeight(i);
            group.alpha = Mathf.Clamp01(alpha);
        }

        public override void OnPlayableDestroy(Playable playable)
        {
            if (group != null) group.alpha = 0f;
        }
    }
}
