// The one camera of the opening film. The Timeline's camera track (CameraShotTrack) tells it every frame where to stand, what
// to look at, how far to zoom and at which distance the picture is sharp; a cut is simply the next clip starting somewhere else.
// The zoom goes to the CinemachineCamera, the sharpness to the depth of field of the film's own Volume.
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Axiom.Story
{
    public class ShotCamera : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera cam;
        [Tooltip("On only while the film's camera is on; its profile holds the depth of field and a stronger vignette.")]
        [SerializeField] private Volume look;

        private DepthOfField sharpness;

        public void Frame(Vector3 position, Quaternion rotation, float fieldOfView, float focusDistance, float blur)
        {
            transform.SetPositionAndRotation(position, rotation);
            LensSettings lens = cam.Lens;
            lens.FieldOfView = fieldOfView;
            cam.Lens = lens;
            look.weight = blur;
            // In the Editor's preview the shared profile would be changed, so the sharpness only moves in Play mode.
            if (!Application.isPlaying) return;
            if (sharpness == null && !look.profile.TryGet(out sharpness)) return;
            sharpness.focusDistance.value = focusDistance;
        }
    }
}
