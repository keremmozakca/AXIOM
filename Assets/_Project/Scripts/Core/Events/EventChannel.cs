// Base class for ScriptableObject event channels. A channel is an asset that both sides reference:
// the sender calls Raise, listeners subscribe to Raised. Neither side needs a reference to the other,
// so guards, the player and the HUD stay decoupled (and nothing has to be found at runtime).
using System;
using UnityEngine;

namespace Axiom.Core.Events
{
    public abstract class EventChannel<T> : ScriptableObject
    {
        public event Action<T> Raised;

        public void Raise(T value) => Raised?.Invoke(value);
    }
}
