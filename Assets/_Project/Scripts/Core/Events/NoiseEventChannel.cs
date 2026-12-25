// Every sound that NPCs can hear goes through this one channel: footsteps, the resonator, breaking glass,
// gunshots and alarms. The same event can later drive audio and the HUD noise ring, so what the player
// hears and what the guard hears are always the same thing.
using UnityEngine;

namespace Axiom.Core.Events
{
    public enum NoiseType { Footstep, Landing, Resonator, Glass, Gunshot, Alarm, Takedown, Machinery, Drag }

    public readonly struct NoiseEvent
    {
        public readonly Vector3 Position;
        public readonly float Radius;
        public readonly NoiseType Type;
        public readonly GameObject Source;

        public NoiseEvent(Vector3 position, float radius, NoiseType type, GameObject source)
        {
            Position = position;
            Radius = radius;
            Type = type;
            Source = source;
        }
    }

    [CreateAssetMenu(fileName = "NoiseChannel", menuName = "AXIOM/Events/Noise Channel")]
    public class NoiseEventChannel : EventChannel<NoiseEvent> { }
}
