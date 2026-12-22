// Every pistol shot goes through this one channel: where it left the muzzle, where it ended and what it hit. The guard only
// reports the shot; whoever draws it (ShotVfxPlayer: muzzle flash, tracer, sparks on the wall) listens here. The sound and
// the noise that other guards hear stay on the NoiseEventChannel (NoiseType.Gunshot).
using UnityEngine;

namespace Axiom.Core.Events
{
    public readonly struct ShotEvent
    {
        public readonly Vector3 Muzzle;
        public readonly Vector3 End;
        public readonly Vector3 Normal;    // the surface at End
        public readonly bool HitSurface;   // a wall or a prop: throws sparks

        public ShotEvent(Vector3 muzzle, Vector3 end, Vector3 normal, bool hitSurface)
        {
            Muzzle = muzzle;
            End = end;
            Normal = normal;
            HitSurface = hitSurface;
        }
    }

    [CreateAssetMenu(fileName = "ShotChannel", menuName = "AXIOM/Events/Shot Channel")]
    public class ShotEventChannel : EventChannel<ShotEvent> { }
}
