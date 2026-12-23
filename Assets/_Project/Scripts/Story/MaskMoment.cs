// MASK MOMENT — what the player sees and hears when Lucian becomes AXIOM at the wardrobe (REDESIGN_PLAN §8.1).
// Listens to PlayerCostumeSwitch.Masked. The cloak in the wardrobe disappears every time; the rest is skipped on a
// checkpoint replay (instant = true):
//   1. Close-up: a CinemachineCamera in the dormitory (higher priority than the follow camera, looking at the
//      player's head) is switched on for closeUpSeconds, with the player's input off. Cinemachine blends to it
//      and back.
//   2. The ∴ mark on the mask flares up and fades back to its normal glow. A MaterialPropertyBlock changes only
//      this renderer; the material asset stays the same.
//   3. The music holds its Tense layer for tenseSeconds (MusicLayerController.Hold), unless the alert is higher.
using System.Collections;
using Axiom.Audio;
using Axiom.Core;
using Axiom.Player;
using UnityEngine;

namespace Axiom.Story
{
    public class MaskMoment : MonoBehaviour
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private PlayerCostumeSwitch costume;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private GameObject closeUpCamera;
        [Tooltip("Includes Cinemachine's blend in and out.")]
        [SerializeField, Min(0.5f)] private float closeUpSeconds = 2.5f;
        [Tooltip("The ∴ mark on AXIOM's mask.")]
        [SerializeField] private Renderer maskMark;
        [Tooltip("The mark's normal emission (same as its material).")]
        [SerializeField, ColorUsage(false, true)] private Color restGlow = new Color(0.85f, 0.36f, 0.04f);
        [Tooltip("How many times brighter the mark is at the start of the flare.")]
        [SerializeField, Min(1f)] private float flare = 6f;
        [SerializeField] private MusicLayerController music;
        [SerializeField, Min(0f)] private float tenseSeconds = 20f;
        [Tooltip("The cloak and mask hanging in the wardrobe: gone once Lucian wears them.")]
        [SerializeField] private GameObject hideWhenMasked;

        private MaterialPropertyBlock block;

        private void OnEnable() => costume.Masked += OnMasked;

        private void OnDisable() => costume.Masked -= OnMasked;

        private void OnMasked(bool instant)
        {
            if (hideWhenMasked != null) hideWhenMasked.SetActive(false);
            if (instant) return;
            if (music != null) music.Hold(AlertLevel.Tense, tenseSeconds);
            StopAllCoroutines();
            StartCoroutine(Play());
        }

        private IEnumerator Play()
        {
            input.SetCutscene(true);
            if (closeUpCamera != null) closeUpCamera.SetActive(true);
            for (float t = 0f; t < closeUpSeconds; t += Time.deltaTime)
            {
                SetGlow(Color.Lerp(restGlow * flare, restGlow, t / closeUpSeconds));
                yield return null;
            }
            SetGlow(restGlow);
            if (closeUpCamera != null) closeUpCamera.SetActive(false);
            input.SetCutscene(false);
        }

        private void SetGlow(Color emission)
        {
            if (maskMark == null) return;
            block ??= new MaterialPropertyBlock();
            maskMark.GetPropertyBlock(block);
            block.SetColor(EmissionId, emission);
            maskMark.SetPropertyBlock(block);
        }
    }
}
