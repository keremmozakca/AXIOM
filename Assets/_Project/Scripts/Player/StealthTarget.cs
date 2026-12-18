// What a guard can perceive of the player, in one place: three sight points (head, chest, feet) that follow
// the capsule height (so crouching lowers them), whether the player is crouching, how fast they move,
// and the IDamageable that guards hit. Guards only reference this component, not the other player scripts.
using Axiom.Core;
using UnityEngine;

namespace Axiom.Player
{
    public class StealthTarget : MonoBehaviour
    {
        [SerializeField] private CharacterController controller;
        [SerializeField] private PlayerStance stance;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private PlayerHealth health;

        public Vector3 Position => transform.position;
        public bool IsCrouching => stance.IsCrouching;
        public float Speed => motor.CurrentSpeed;
        public bool IsDead => health.IsDead;
        public IDamageable Damageable => health;

        public const int SightPointCount = 3;

        // Fills the buffer with world positions: 0 = head, 1 = chest, 2 = feet.
        public void GetSightPoints(Vector3[] buffer)
        {
            Vector3 feet = transform.position;
            float height = controller.height;
            buffer[0] = feet + Vector3.up * (height - 0.15f);
            buffer[1] = feet + Vector3.up * (height * 0.6f);
            buffer[2] = feet + Vector3.up * 0.2f;
        }
    }
}
