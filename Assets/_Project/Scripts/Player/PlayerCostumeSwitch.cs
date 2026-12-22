// PLAYER COSTUME SWITCH — the key moment of REDESIGN_PLAN §8.1: Lucian goes through the prologue and the east
// corridor in his academy uniform, and becomes AXIOM (mask, cloak) at the wardrobe in his dormitory room.
// Both costume groups are already on the player's body (dressed in edit mode by CostumeKit, step 20); this script
// only shows one of them and swaps the body material (skin while the face is bare, navy under the AXIOM costume).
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
        [Tooltip("The body's own renderers (face, neck and hands show between the costume pieces).")]
        [SerializeField] private Renderer[] bodyRenderers = Array.Empty<Renderer>();
        [SerializeField] private Material skinMaterial;
        [SerializeField] private Material uniformMaterial;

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
            Material body = masked ? uniformMaterial : skinMaterial;
            if (body == null) return;
            foreach (Renderer r in bodyRenderers)
                if (r != null) r.sharedMaterial = body;
        }
    }
}
