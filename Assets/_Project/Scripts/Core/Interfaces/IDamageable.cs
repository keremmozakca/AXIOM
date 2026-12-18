// Anything that can lose health (the player now; breakable objects later).
using UnityEngine;

namespace Axiom.Core
{
    public interface IDamageable
    {
        void TakeDamage(float amount, Vector3 sourcePosition);
    }
}
