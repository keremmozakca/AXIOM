// MESMER LENS — GDD: "eye contact, one command, once per NPC"; 3 uses, 15 m, line-of-sight raycast. Q / RB.
// Every frame it picks the target: among the registered ICommandables within range, with a clear line of sight
// from the camera to their eyes, the one closest to the centre of the screen (inside lookAngle). It reports the
// target only when it changes (TargetChanged), for the HUD prompt and the ring under the guard.
// Pressing Mesmer spends a charge on the GadgetBelt and gives the order:
//   the target's preferred order (OpenDoor for the archivist with the key), else
//   SearchThere at the aim point while aiming (RMB / LT held), else
//   ForgetAndSleep (sleeps for the gadget's Effect Duration).
// A target that already obeyed once is shown (grey ring) but cannot be used. The lens is also slot 3 of the
// belt, so its charges show on the gadget wheel; the Use button works too while it is selected.
using System;
using Axiom.Audio;
using Axiom.Core;
using Axiom.Player;
using UnityEngine;

namespace Axiom.Gadgets
{
    public class MesmerLens : MonoBehaviour
    {
        [SerializeField] private GadgetData data;
        [SerializeField] private GadgetBelt belt;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Transform cameraTransform;
        [Tooltip("Walls and props that block eye contact.")]
        [SerializeField] private LayerMask blockingLayers;
        [Tooltip("How far (degrees) from the centre of the screen a target may be.")]
        [SerializeField, Range(1f, 60f)] private float lookAngle = 20f;
        [SerializeField] private AudioOneShotPool audioPool;
        [SerializeField] private SoundSet useSound;

        public event Action<ICommandable, MesmerOrder> TargetChanged; // target (null = none), order it would get
        public event Action<ICommandable, MesmerOrder> Used;

        public ICommandable Target { get; private set; }
        public MesmerOrder PendingOrder { get; private set; }

        private void OnEnable()
        {
            input.MesmerPressed += OnMesmer;
            input.UseGadgetPressed += OnUseGadget;
        }

        private void OnDisable()
        {
            input.MesmerPressed -= OnMesmer;
            input.UseGadgetPressed -= OnUseGadget;
            SetTarget(null, MesmerOrder.ForgetAndSleep);
        }

        private void Update()
        {
            ICommandable best = FindTarget();
            MesmerOrder order = best == null ? MesmerOrder.ForgetAndSleep : ChooseOrder(best);
            if (best != Target || order != PendingOrder) SetTarget(best, order);
        }

        private ICommandable FindTarget()
        {
            ICommandable best = null;
            float bestAngle = lookAngle;
            Vector3 eye = cameraTransform.position;
            foreach (ICommandable candidate in Commandables.All)
            {
                if ((candidate.Body.position - transform.position).sqrMagnitude > data.effectRadius * data.effectRadius) continue;
                Vector3 toTarget = candidate.EyePosition - eye;
                float distance = toTarget.magnitude;
                float angle = Vector3.Angle(cameraTransform.forward, toTarget);
                if (angle >= bestAngle) continue;
                if (!candidate.WasCommanded && !candidate.IsEligible) continue;
                if (Physics.Raycast(eye, toTarget / distance, distance - 0.3f, blockingLayers, QueryTriggerInteraction.Ignore)) continue;
                best = candidate;
                bestAngle = angle;
            }
            return best;
        }

        private MesmerOrder ChooseOrder(ICommandable target)
        {
            if (target.PreferredOrder == MesmerOrder.OpenDoor) return MesmerOrder.OpenDoor;
            return input.AimHeld ? MesmerOrder.SearchThere : MesmerOrder.ForgetAndSleep;
        }

        private void SetTarget(ICommandable target, MesmerOrder order)
        {
            Target = target;
            PendingOrder = order;
            TargetChanged?.Invoke(target, order);
        }

        private void OnUseGadget()
        {
            if (belt.Selected == data) OnMesmer();
        }

        private void OnMesmer()
        {
            if (Target == null || Target.WasCommanded || belt.GetCharges(data) <= 0) return;
            Vector3 point = PendingOrder == MesmerOrder.SearchThere ? AimPoint() : Target.Body.position;
            if (!Target.TryCommand(PendingOrder, point, data.effectDuration)) return;
            belt.TryUse(data);
            if (audioPool != null) audioPool.Play(useSound, transform.position + Vector3.up * 1.6f);
            Used?.Invoke(Target, PendingOrder);
            SetTarget(Target, PendingOrder); // now shown as used (grey)
        }

        // Where the centre of the screen points, at most 30 m away (the spot the guard is sent to search).
        private Vector3 AimPoint()
        {
            var ray = new Ray(cameraTransform.position, cameraTransform.forward);
            return Physics.Raycast(ray, out RaycastHit hit, 30f, blockingLayers, QueryTriggerInteraction.Ignore)
                ? hit.point
                : ray.GetPoint(30f);
        }
    }
}
