// One DialogueTrack clip: a speaker and a line, shown while the playhead is inside the clip.
using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.Story
{
    [Serializable]
    public class DialogueClip : PlayableAsset, ITimelineClipAsset
    {
        [Tooltip("Text keys, e.g. speaker.lenz and prologue.welcome.")]
        public string speakerKey, lineKey;

        public ClipCaps clipCaps => ClipCaps.None;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<DialogueBehaviour>.Create(graph);
            DialogueBehaviour behaviour = playable.GetBehaviour();
            behaviour.speakerKey = speakerKey;
            behaviour.lineKey = lineKey;
            return playable;
        }
    }

    public class DialogueBehaviour : PlayableBehaviour
    {
        public string speakerKey, lineKey;
    }
}
