// VOLTA PLACER — the Volta trap in the player's hand (only while it is the belt's selected gadget).
//   Hold Aim (right mouse / LT): a see-through trap shows where it would go, with a ring as wide as its trigger.
//   Use Gadget (left mouse / RT):
//     - facing a Volta socket within reach (a locked door panel): the trap is fixed to it and overloads the lock;
//     - otherwise: a trap from the pool is put on the floor in front of the player (a downward raycast finds it), but never
//       through a wall.
// Preview and placing ask the same method (TryFindSpot), so the trap always goes where the preview was.
// Each use spends one charge from the GadgetBelt. Nothing is instantiated: the traps wait disabled in Pools/VoltaPool.
using System;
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
        [SerializeField] private VoltaTrap[] pool = Array.Empty<VoltaTrap>();
        [Tooltip("How far in front of the player's feet the trap is put down.")]
        [SerializeField, Min(0f)] private float placeDistance = 1.2f;
        [Tooltip("The trap's own half width: it keeps this far from a wall.")]
        [SerializeField, Min(0f)] private float wallMargin = 0.3f;
        [Tooltip("Layers the trap can be put down on.")]
        [SerializeField] private LayerMask groundLayers;
        [Tooltip("Furthest distance (m) to a door panel the trap can be fixed to.")]
        [SerializeField, Min(0.5f)] private float socketReach = 2f;
        [SerializeField, Range(10f, 180f)] private float socketAngle = 75f;

        [Header("Preview while aiming")]
        [Tooltip("The see-through trap (no collider, switched off in the scene).")]
        [SerializeField] private GameObject preview;
        [SerializeField] private GroundRing triggerRing;

        public event Action Placed;

        private void Awake() => preview.SetActive(false);

        private void OnEnable() => input.UseGadgetPressed += OnUsePressed;

        private void OnDisable()
        {
            input.UseGadgetPressed -= OnUsePressed;
            ShowPreview(false, null, default);
        }

        // Follows the player while he aims, so it is moved every frame (and only then).
        private void Update()
        {
            bool aiming = input.AimHeld && belt.Selected == data && belt.GetCharges(data) > 0;
            if (!aiming && !preview.activeSelf) return;
            IVoltaSocket socket = null;
            Vector3 point = default;
            ShowPreview(aiming && TryFindSpot(out socket, out point), socket, point);
        }

        private void ShowPreview(bool visible, IVoltaSocket socket, Vector3 point)
        {
            preview.SetActive(visible);
            if (visible) preview.transform.SetPositionAndRotation(point, socket == null
                ? Quaternion.LookRotation(transform.forward)
                : Quaternion.LookRotation(Vector3.up, -transform.forward)); // its foot against the door panel
            if (visible && socket == null) triggerRing.Show(point, data.effectRadius);
            else triggerRing.Hide();
        }

        private void OnUsePressed()
        {
            if (belt.Selected != data || belt.GetCharges(data) <= 0 || !TryFindSpot(out IVoltaSocket socket, out Vector3 point)) return;
            VoltaTrap trap = socket == null ? FreeTrap() : null;
            if (socket == null && trap == null || !belt.TryUse(data)) return;
            if (socket != null) socket.AcceptVolta();
            else trap.Place(point, Quaternion.LookRotation(transform.forward));
            Placed?.Invoke();
        }

        // A door panel in front of the player, or the floor (then socket is null). False = no room here.
        private bool TryFindSpot(out IVoltaSocket socket, out Vector3 point)
        {
            socket = FindSocket();
            point = socket != null ? socket.Position : default;
            if (socket != null) return true;

            Vector3 chest = transform.position + Vector3.up;
            float distance = placeDistance;
            if (Physics.Raycast(chest, transform.forward, out RaycastHit wall, placeDistance + wallMargin, groundLayers,
                    QueryTriggerInteraction.Ignore)) distance = Mathf.Max(0f, wall.distance - wallMargin);
            if (!Physics.Raycast(chest + transform.forward * distance, Vector3.down, out RaycastHit floor, 3f, groundLayers,
                    QueryTriggerInteraction.Ignore)) return false;
            point = floor.point;
            return true;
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
