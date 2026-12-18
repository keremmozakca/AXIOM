// Anything that reacts to noises from the NoiseEventChannel (guard hearing now; the mechanical hound later).
using Axiom.Core.Events;

namespace Axiom.Core
{
    public interface INoiseListener
    {
        void OnNoise(NoiseEvent noise);
    }
}
