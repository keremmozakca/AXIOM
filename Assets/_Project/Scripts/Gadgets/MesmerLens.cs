// MESMER LENS — GDD: "eye contact, one command, once per NPC"; 3 uses, 15 m, line-of-sight raycast. Q / RB.
// Every frame it picks the target: among the registered ICommandables within range, with a clear line of sight
// from the camera to their eyes, the one closest to the centre of the screen (inside lookAngle). Somebody who can be
// commanded comes before somebody who cannot. It reports the target only when it changes (TargetChanged), for the HUD
// prompt and the ring under his feet.
// Pressing Mesmer spends a charge on the GadgetBelt and gives the order:
//   the target's preferred order (OpenDoor for the archivist with the key, Forget for a scared civilian), else
//   SearchThere at the aim point while aiming (RMB / LT held), else
//   ForgetAndSleep (sleeps for the gadget's Effect Duration).
// Somebody who cannot be commanded has a reason (MesmerBlock). "Already used" always shows; "alarmed" and "no eye contact"
// show while the lens is the selected gadget, or for a moment after pressing Mesmer in vain: the answer to "why not?".
// The lens is also slot 3 of the belt, so its charges show on the gadget wheel; the Use button works too while it is selected.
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
        [Tooltip("Somebody closer than this (m) may be further from the centre: in a corner the camera is pressed against the player\n" +
                 "and a person right in front of him stands at the edge of the screen.")]
        [SerializeField, Min(0f)] private float closeDistance = 4f;
        [SerializeField, Range(1f, 90f)] private float closeAngle = 50f;
        [Tooltip("Seconds the reason stays on screen after pressing Mesmer in vain.")]
        [SerializeField, Min(0f)] private float reasonTime = 1.5f;
        [SerializeField] private AudioOneShotPool audioPool;
        [SerializeField] private SoundSet useSound;

        public event Action<ICommandable, MesmerOrder> TargetChanged; // target (null = none), order it would get
        public event Action<ICommandable, MesmerOrder> Used;

        public ICommandable Target { get; private set; }
        public MesmerOrder PendingOrder { get; private set; }
        public MesmerBlock Block { get; private set; } // why the target cannot be commanded (None = ready)
        public bool IsReady => Target != null && Block == MesmerBlock.None;

        private float reasonUntil;

        private void OnEnable()
        {
            input.MesmerPressed += OnMesmer;
            input.UseGadgetPressed += OnUseGadget;
        }

        private void OnDisable()
        {
            input.MesmerPressed -= OnMesmer;
            input.UseGadgetPressed -= OnUseGadget;
            SetTarget(null, MesmerOrder.ForgetAndSleep, MesmerBlock.Unavailable);
        }

        private void Update()
        {
            ICommandable best = FindTarget(out MesmerBlock block);
            MesmerOrder order = best == null ? MesmerOrder.ForgetAndSleep : ChooseOrder(best);
            if (best != Target || order != PendingOrder || block != Block) SetTarget(best, order, block);
        }

        private ICommandable FindTarget(out MesmerBlock block)
        {
            ICommandable best = null;
            block = MesmerBlock.Unavailable;
            float bestAngle = float.MaxValue;
            bool showReasons = belt.Selected == data || Time.time < reasonUntil;
            Vector3 eye = cameraTransform.position;
            foreach (ICommandable candidate in Commandables.All)
            {
                float away = Vector3.Distance(candidate.Body.position, transform.position);
                if (away > data.effectRadius) continue;
                Vector3 toTarget = candidate.EyePosition - eye;
                float angle = Vector3.Angle(cameraTransform.forward, toTarget);
                if (angle >= (away < closeDistance ? closeAngle : lookAngle)) continue;

                MesmerBlock why = candidate.Block;
                if (why == MesmerBlock.Unavailable) continue;
                bool ready = why == MesmerBlock.None, bestReady = block == MesmerBlock.None;
                if (!ready && why != MesmerBlock.AlreadyCommanded && !showReasons) continue;
                if (best != null && (ready == bestReady ? angle >= bestAngle : bestReady)) continue;

                float distance = toTarget.magnitude;
                if (Physics.Raycast(eye, toTarget / distance, distance - 0.3f, blockingLayers, QueryTriggerInteraction.Ignore)) continue;
                best = candidate;
                bestAngle = angle;
                block = why;
            }
            return best;
        }

        private MesmerOrder ChooseOrder(ICommandable target)
        {
            MesmerOrder preferred = target.PreferredOrder;
            if (preferred == MesmerOrder.OpenDoor || preferred == MesmerOrder.Forget) return preferred;
            return input.AimHeld ? MesmerOrder.SearchThere : MesmerOrder.ForgetAndSleep;
        }

        private void SetTarget(ICommandable target, MesmerOrder order, MesmerBlock block)
        {
            Target = target;
            PendingOrder = order;
            Block = block;
            TargetChanged?.Invoke(target, order);
        }

        private void OnUseGadget()
        {
            if (belt.Selected == data) OnMesmer();
        }

        private void OnMesmer()
        {
            if (belt.GetCharges(data) <= 0) return;
            if (!IsReady)
            {
                reasonUntil = Time.time + reasonTime;
                return;
            }
            ICommandable target = Target;
            MesmerOrder order = PendingOrder;
            Vector3 point = order == MesmerOrder.SearchThere ? AimPoint() : target.Body.position;
            if (!target.TryCommand(order, point, data.effectDuration)) return;
            belt.TryUse(data);
            if (audioPool != null) audioPool.Play(useSound, transform.position + Vector3.up * 1.6f);
            Used?.Invoke(target, order);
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
