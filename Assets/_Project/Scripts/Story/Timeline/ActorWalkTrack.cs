// Timeline track for the prologue: each clip sends the bound PrologueActor walking to a point when the clip starts
// (the clip's length is only how long the walk is expected to take; the NavMeshAgent does the walking).
using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.Story
{
    [TrackColor(0.35f, 0.55f, 0.85f)]
    [TrackBindingType(typeof(PrologueActor))]
    [TrackClipType(typeof(ActorWalkClip))]
    public class ActorWalkTrack : TrackAsset { }
}
