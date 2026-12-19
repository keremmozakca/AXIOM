// VOLTA PLACER — Use Gadget (left mouse / RT) while the Volta trap is the belt's selected gadget:
//   - facing a Volta socket within reach (a locked door panel): the trap is fixed to it and overloads the lock;
//   - otherwise: a trap from the pool is put on the floor in front of the player (a downward raycast finds it).
// Each use spends one charge from the GadgetBelt. Nothing is instantiated: the traps wait disabled in
// Pools/VoltaPool.
using Axiom.Core;
using Axiom.Player;
using UnityEngine;

namespace Axiom.Gadgets
{
    public class VoltaPlacer : MonoBehaviour
    {
        [SerializeField] private GadgetData data;
        [SerializeField] private GadgetBelt belt;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private VoltaTrap[] pool = System.Array.Empty<VoltaTrap>();
        [Tooltip("How far in front of the player's feet the trap is put down.")]
        [SerializeField, Min(0f)] private float placeDistance = 1.2f;
        [Tooltip("Layers the trap can be put down on.")]
        [SerializeField] private LayerMask groundLayers;
        [Tooltip("Furthest distance (m) to a door panel the trap can be fixed to.")]
        [SerializeField, Min(0.5f)] private float socketReach = 2f;
        [SerializeField, Range(10f, 180f)] private float socketAngle = 75f;

        private void OnEnable() => input.UseGadgetPressed += OnUsePressed;

        private void OnDisable() => input.UseGadgetPressed -= OnUsePressed;

        private void OnUsePressed()
        {
            if (belt.Selected != data || belt.GetCharges(data) <= 0) return;

            IVoltaSocket socket = FindSocket();
            if (socket != null)
            {
                belt.TryUse(data);
                socket.AcceptVolta();
                return;
            }

            VoltaTrap trap = FreeTrap();
            Vector3 origin = transform.position + transform.forward * placeDistance + Vector3.up;
            if (trap == null || !Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 3f, groundLayers,
                    QueryTriggerInteraction.Ignore)) return;
            if (belt.TryUse(data)) trap.Place(hit.point, Quaternion.LookRotation(transform.forward));
        }

        private IVoltaSocket FindSocket()
        {
            IVoltaSocket best = null;
            float bestDistance = socketReach;
            foreach (IVoltaSocket socket in VoltaSockets.All)
            {
                if (!socket.CanAcceptVolta) continue;
                Vector3 flat = socket.Position - transform.position;
                flat.y = 0f;
                if (flat.magnitude > bestDistance || Vector3.Angle(transform.forward, flat) > socketAngle) continue;
                best = socket;
                bestDistance = flat.magnitude;
            }
            return best;
        }

        private VoltaTrap FreeTrap()
        {
            foreach (VoltaTrap trap in pool)
                if (trap.IsAvailable) return trap;
            return null;
        }
    }
}
