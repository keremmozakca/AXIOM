// One shot of the opening film: the camera glides from a start to an end during the clip.
//   place and look-at point : metres in the world; the camera always looks at the look-at point;
//   field of view           : smaller = closer; changing it during the shot is a zoom;
//   focus                   : the distance at which the picture is sharp;
//   blur                    : 1 = everything in front of and behind the focus is soft, 0 = all sharp (views over the city);
//   sway                    : how much the camera breathes, as if somebody held it.
using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.Story
{
    [Serializable]
    public struct CameraShot
    {
        public Vector3 from, to, lookFrom, lookTo;
        public Vector2 fieldOfView, focus; // x = at the start, y = at the end
        [Range(0f, 1f)] public float blur;
        [Min(0f)] public float sway;       // degrees
        [Tooltip("Starts and stops softly. Off = the same speed all the time, for a shot that is cut in the middle of the move.")]
        public bool soft;

        public void Apply(ShotCamera camera, float time, float duration)
        {
            float t = Mathf.Clamp01(time / Mathf.Max(duration, 0.01f));
            if (soft) t = Mathf.SmoothStep(0f, 1f, t);
            Vector3 position = Vector3.Lerp(from, to, t);
            Quaternion rotation = Quaternion.LookRotation(Vector3.Lerp(lookFrom, lookTo, t) - position);
            float x = Mathf.PerlinNoise(time * 0.35f, 3.7f) - 0.5f, y = Mathf.PerlinNoise(8.1f, time * 0.3f) - 0.5f;
            rotation *= Quaternion.Euler(x * 2f * sway, y * 2f * sway, 0f);
            camera.Frame(position, rotation, Mathf.Lerp(fieldOfView.x, fieldOfView.y, t), Mathf.Lerp(focus.x, focus.y, t), blur);
        }
    }

    [Serializable]
    public class CameraShotClip : PlayableAsset, ITimelineClipAsset
    {
        public CameraShot shot;

        public ClipCaps clipCaps => ClipCaps.None;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<CameraShotBehaviour>.Create(graph);
            playable.GetBehaviour().shot = shot;
            return playable;
        }
    }

    public class CameraShotBehaviour : PlayableBehaviour
    {
        public CameraShot shot;
    }
}
