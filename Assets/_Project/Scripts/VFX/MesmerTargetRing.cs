// MESMER TARGET RING — GDD HUD: "a gold ∴ around the valid target; grey and crossed out on an NPC that was already
// commanded". A pre-placed flat ring (two child renderers: gold and grey) that MesmerLens.TargetChanged moves
// under the current target. It follows the target's feet in LateUpdate (the guard walks) and turns slowly.
using Axiom.Core;
using Axiom.Gadgets;
using UnityEngine;

namespace Axiom.VFX
{
    public class MesmerTargetRing : MonoBehaviour
    {
        [SerializeField] private MesmerLens lens;
        [SerializeField] private GameObject goldRing;
        [SerializeField] private GameObject usedRing;
        [SerializeField] private float spinSpeed = 30f;
        [SerializeField] private float heightAboveFeet = 0.05f;

        private Transform target;

        private void OnEnable()
        {
            lens.TargetChanged += OnTargetChanged;
            OnTargetChanged(null, MesmerOrder.ForgetAndSleep);
        }

        private void OnDisable() => lens.TargetChanged -= OnTargetChanged;

        private void OnTargetChanged(ICommandable newTarget, MesmerOrder order)
        {
            target = newTarget?.Body;
            bool used = newTarget != null && newTarget.WasCommanded;
            goldRing.SetActive(newTarget != null && !used);
            usedRing.SetActive(used);
        }

        private void LateUpdate()
        {
            if (target == null) return;
            transform.position = target.position + Vector3.up * heightAboveFeet;
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        }
    }
}
