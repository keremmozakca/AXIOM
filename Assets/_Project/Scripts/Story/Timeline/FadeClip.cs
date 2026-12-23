// One FadeTrack clip. It has no settings of its own: its length and its ease in / ease out say everything.
using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.Story
{
    [Serializable]
    public class FadeClip : PlayableAsset, ITimelineClipAsset
    {
        public ClipCaps clipCaps => ClipCaps.Blending; // needed for ease in and ease out

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner) => Playable.Create(graph);
    }
}
