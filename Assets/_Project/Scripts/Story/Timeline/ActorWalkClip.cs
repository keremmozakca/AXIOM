// One ActorWalkTrack clip: walk the bound actor to destination, then turn to faceYaw.
using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.Story
{
    [Serializable]
    public class ActorWalkClip : PlayableAsset, ITimelineClipAsset
    {
        public Vector3 destination;
        public float speed = 1.4f;
        [Tooltip("Which way the actor turns once there (degrees around Y).")]
        public float faceYaw;

        public ClipCaps clipCaps => ClipCaps.None;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<ActorWalkBehaviour>.Create(graph);
            ActorWalkBehaviour behaviour = playable.GetBehaviour();
            behaviour.destination = destination;
            behaviour.speed = speed;
            behaviour.faceYaw = faceYaw;
            return playable;
        }
    }

    public class ActorWalkBehaviour : PlayableBehaviour
    {
        public Vector3 destination;
        public float speed;
        public float faceYaw;

        private bool sent;

        public override void OnBehaviourPlay(Playable playable, FrameData info) => sent = false;

        // The binding (the actor) only arrives in ProcessFrame: send the order on the clip's first frame.
        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (sent || !Application.isPlaying || !(playerData is PrologueActor actor)) return;
            sent = true;
            actor.WalkTo(destination, speed, faceYaw);
        }
    }
}
