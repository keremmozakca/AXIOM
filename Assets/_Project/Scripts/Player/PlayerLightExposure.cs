// LIGHT EXPOSURE — is the player standing in light right now?
// Each frame it checks two things:
//   1. Is the player's chest inside any LightZone (the pool of light around a lamp)?
//   2. Did a searchlight beam touch the player in the last beamGraceTime seconds?
// Either one = lit. Everywhere else (moonlight, arcades) is dark, and guards see only half as far.
// Guards read the answer through StealthTarget.IsLit. LitChanged fires only when the answer flips,
// so a HUD "light gem" can listen to it without polling.
using System;
using Axiom.World;
using UnityEngine;

namespace Axiom.Player
{
    public class PlayerLightExposure : MonoBehaviour
    {
        [Tooltip("Height above the feet that must be inside a light zone (about chest height).")]
        [SerializeField, Min(0f)] private float checkHeight = 1f;
        [Tooltip("Seconds the player stays lit after a searchlight beam last touched them.")]
        [SerializeField, Min(0f)] private float beamGraceTime = 0.2f;

        private float beamLitUntil;

        public bool IsLit { get; private set; }
        public event Action<bool> LitChanged;

        // Called every frame by a searchlight while its beam is on the player.
        public void LightByBeam()
        {
            beamLitUntil = Time.time + beamGraceTime;
        }

        private void Update()
        {
            bool lit = Time.time < beamLitUntil || IsInsideLightZone();
            if (lit == IsLit) return;
            IsLit = lit;
            LitChanged?.Invoke(lit);
        }

        private bool IsInsideLightZone()
        {
            Vector3 point = transform.position + Vector3.up * checkHeight;
            foreach (LightZone zone in LightZone.All)
                if (zone.Contains(point)) return true;
            return false;
        }
    }
}
