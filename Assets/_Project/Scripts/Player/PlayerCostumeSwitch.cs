// PLAYER COSTUME SWITCH — the key moment of REDESIGN_PLAN §8.1: Lucian goes through the prologue and the east
// corridor in his academy uniform, and becomes AXIOM (mask, cloak) at the wardrobe in his dormitory room.
// Both costume groups are already on the player's body (dressed in edit mode by CostumeKit, step 20); this script
// only shows one of them. The whole body (navy: AXIOM's uniform) is drawn only under the AXIOM costume; Lucian's clothes
// bring their own head and hands, so no skin can poke through the cloth.
// It listens to ObjectiveManager.ObjectiveCompleted for the mask objective, so it also works when a checkpoint
// reload replays the objectives already done (instant = true). Masked fires once; its flag is that "instant", so
// the moment's effects (MaskMoment) are skipped on a replay.
using System;
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.Player
{
    public class PlayerCostumeSwitch : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectives;
        [Tooltip("Completed at the wardrobe: PUT ON THE MASK.")]
        [SerializeField] private ObjectiveData maskObjective;
        [SerializeField] private GameObject studentCostume;
        [SerializeField] private GameObject axiomCostume;
        [Tooltip("The body's own renderers: AXIOM's navy uniform. Hidden while Lucian wears the student costume.")]
        [SerializeField] private Renderer[] bodyRenderers = Array.Empty<Renderer>();

        public bool IsMasked { get; private set; }
        public event Action<bool> Masked; // true = replayed instantly from a checkpoint

        private void Awake() => Apply(false);

        private void OnEnable()
        {
            if (objectives != null) objectives.ObjectiveCompleted += OnObjectiveCompleted;
        }

        private void OnDisable()
        {
            if (objectives != null) objectives.ObjectiveCompleted -= OnObjectiveCompleted;
        }

        private void OnObjectiveCompleted(ObjectiveData done, bool instant)
        {
            if (done != maskObjective || IsMasked) return;
            Apply(true);
            Masked?.Invoke(instant);
        }

        private void Apply(bool masked)
        {
            IsMasked = masked;
            if (studentCostume != null) studentCostume.SetActive(!masked);
            if (axiomCostume != null) axiomCostume.SetActive(masked);
            foreach (Renderer r in bodyRenderers)
                if (r != null) r.enabled = masked;
        }
    }
}
