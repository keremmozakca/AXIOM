// Timeline track for the prologue's dialogue boxes (GDD: "short dialogue boxes"). Each clip is one line: while the
// playhead is inside it, the bound DialogueBoxView shows the speaker and the line; between clips it is hidden.
// The mixer tells the view only when the line changes, so the UI is not rewritten every frame.
using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.Story
{
    [TrackColor(0.85f, 0.7f, 0.35f)]
    [TrackBindingType(typeof(DialogueBoxView))]
    [TrackClipType(typeof(DialogueClip))]
    public class DialogueTrack : TrackAsset
    {
        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) =>
            ScriptPlayable<DialogueMixerBehaviour>.Create(graph, inputCount);
    }

    public class DialogueMixerBehaviour : PlayableBehaviour
    {
        private DialogueBehaviour shown;
        private DialogueBoxView view;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            view = playerData as DialogueBoxView;
            if (view == null) return;
            DialogueBehaviour active = null;
            for (int i = 0; i < playable.GetInputCount(); i++)
            {
                if (playable.GetInputWeight(i) <= 0f) continue;
                active = ((ScriptPlayable<DialogueBehaviour>)playable.GetInput(i)).GetBehaviour();
                break;
            }
            if (active == shown) return;
            shown = active;
            if (active == null) view.Hide();
            else view.Show(active.speakerKey, active.lineKey);
        }

        public override void OnPlayableDestroy(Playable playable)
        {
            if (view != null) view.Hide();
        }
    }
}
