// LIGHT EXPOSURE — how much light is the player standing in right now? (Level 0..1, and IsLit = any light at all)
// Each frame it checks two things:
//   1. How deep is the player's chest inside a LightZone (the pool of light around a lamp)? The edge is soft.
//   2. Did a searchlight beam touch the player in the last beamGraceTime seconds?
// A beam = full light. Everywhere else (moonlight, arcades) is dark, and guards need about three times as long to
// recognise him. Guards read the answer through StealthTarget.LightLevel. LitChanged fires only when the answer flips,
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
        public float Level { get; private set; }
        public event Action<bool> LitChanged;

        // Called every frame by a searchlight while its beam is on the player.
        public void LightByBeam()
        {
            beamLitUntil = Time.time + beamGraceTime;
        }

        private void Update()
        {
            Level = Time.time < beamLitUntil ? 1f : LightZone.LevelAt(transform.position + Vector3.up * checkHeight);
            bool lit = Level > 0f;
            if (lit == IsLit) return;
            IsLit = lit;
            LitChanged?.Invoke(lit);
        }
    }
}
