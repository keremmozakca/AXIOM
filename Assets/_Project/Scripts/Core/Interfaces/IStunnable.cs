// Anything a Volta trap can stun (guards). TryStun returns false when it cannot be stunned right now
// (knocked out, or already stunned), so the trap stays armed for the next one.
namespace Axiom.Core
{
    public interface IStunnable
    {
        bool TryStun(float seconds);
    }
}
