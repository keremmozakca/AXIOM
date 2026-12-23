// Timeline track of the opening film's camera: one clip = one shot. The mixer looks which clip the playhead is in, asks it for
// the camera's place at that moment and hands it to the bound ShotCamera.
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.Story
{
    [TrackColor(0.8f, 0.35f, 0.3f)]
    [TrackBindingType(typeof(ShotCamera))]
    [TrackClipType(typeof(CameraShotClip))]
    public class CameraShotTrack : TrackAsset
    {
        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) =>
            ScriptPlayable<CameraShotMixer>.Create(graph, inputCount);
    }

    public class CameraShotMixer : PlayableBehaviour
    {
        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (playerData is not ShotCamera camera) return;
            for (int i = 0; i < playable.GetInputCount(); i++)
            {
                if (playable.GetInputWeight(i) <= 0f) continue;
                var input = (ScriptPlayable<CameraShotBehaviour>)playable.GetInput(i);
                input.GetBehaviour().shot.Apply(camera, (float)input.GetTime(), (float)input.GetDuration());
                return;
            }
        }
    }
}
