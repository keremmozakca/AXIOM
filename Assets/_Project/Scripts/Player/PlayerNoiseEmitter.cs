// Turns the player's movement into noise events: a footstep noise every step interval while moving on the
// ground (walk 3 m, sprint 8 m, crouch silent, dragging a body 2.5 m) and a louder one when landing hard.
// The events go to the NoiseEventChannel, where the guards' HearingSensor listens.
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.Player
{
    public class PlayerNoiseEmitter : MonoBehaviour
    {
        [SerializeField] private NoiseSettings settings;
        [SerializeField] private NoiseEventChannel noiseChannel;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private PlayerStance stance;
        [Tooltip("Below this speed (m/s) the player counts as standing still.")]
        [SerializeField, Min(0f)] private float movingSpeedThreshold = 0.5f;

        private float stepTimer;

        private void OnEnable() => motor.Landed += OnLanded;

        private void OnDisable() => motor.Landed -= OnLanded;

        private void Update()
        {
            if (!motor.IsGrounded || motor.CurrentSpeed < movingSpeedThreshold)
            {
                stepTimer = 0f;
                return;
            }

            float interval = motor.IsDragging ? settings.dragInterval
                : motor.IsSprinting ? settings.sprintStepInterval : settings.walkStepInterval;
            stepTimer += Time.deltaTime;
            if (stepTimer < interval) return;
            stepTimer = 0f;
            if (motor.IsDragging)
            {
                Emit(settings.dragRadius, NoiseType.Drag);
                return;
            }

            float radius = stance.IsCrouching ? settings.crouchRadius
                : motor.IsSprinting ? settings.sprintRadius
                : settings.walkRadius;
            Emit(radius, NoiseType.Footstep);
        }

        private void OnLanded(float fallSpeed)
        {
            if (fallSpeed >= settings.landingMinFallSpeed) Emit(settings.landingRadius, NoiseType.Landing);
        }

        private void Emit(float radius, NoiseType type)
        {
            if (radius <= 0f) return;
            noiseChannel.Raise(new NoiseEvent(transform.position, radius, type, gameObject));
        }
    }
}
